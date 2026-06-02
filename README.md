# AutoQ Agentic AI Solution

The **AutoQ Agentic AI Solution** is an enterprise-grade, agent-based architecture designed to automate the selection and processing of insurance claims. Built on **.NET 9** and the **Microsoft Semantic Kernel**, it replaces traditional, rigid queueing systems with intelligent AI agents that dynamically process claims through Stored Procedures while applying multi-tier token cost optimization.

---

## 🧩 Architecture Flow

The workflow is highly modular, splitting claim *selection* and *processing* into distinct agentic behaviors orchestrated by background workers.

```mermaid
graph TD
    subgraph Trigger & Selection
        A[Worker Service Timer] -->|Fetch Active| B[(Custom Solution DB)]
        B --> C[AgentFactory]
        C --> D[SelectionAgent]
        D -->|Resolve DBs| E[Environment API]
        E -->|Execute Selection SP| F{QNXT API Proxy}
        F -->|Return Claims| G[Queue Router]
        G -->|Push Message| H(((Azure Service Bus)))
    end

    subgraph Processing & AI Routing
        H -->|Dequeue Claim| I[ProcessingWorker]
        I --> J[ProcessingAgent]
        J --> K{Semantic Cache Check}
        K -->|Hit: Reuse Decision| L[Execute Processing SP]
        K -->|Miss: Validate| M[Deterministic Rules]
        
        M -->|Rule Passed: Needs AI| N{Model Router}
        N -->|Simple Pattern| O(GPT-4o-mini)
        N -->|Complex Pattern| P(GPT-4o)
        
        O --> L
        P --> L
        L --> F
    end

    L --> Q[Audit & OpenTelemetry]
```

---

## 📂 Solution Structure

The repository follows a clean architecture model:

- **`AutoQ.AgenticAI.Domain`**: Core entities (`Claim`, `CustomSolution`, `QueueEntry`).
- **`AutoQ.AgenticAI.Shared`**: Utilities, Constants, and Telemetry setup.
- **`AutoQ.AgenticAI.Infrastructure`**: External integrations (Redis, Service Bus, QNXT API client).
- **`AutoQ.AgenticAI.Plugins`**: Semantic Kernel plugins (`QnxtApiPlugin`, `EnvironmentResolverPlugin`).
- **`AutoQ.AgenticAI.Agents`**: Microsoft Agent Framework definitions (`SelectionAgent`, `ProcessingAgent`, `QueueRouterAgent`).
- **`AutoQ.AgenticAI.Worker`**: Background services (`ClaimSelectionWorker`, `ClaimProcessingWorker`).
- **`AutoQ.AgenticAI.Api`**: Minimal APIs acting as a secure proxy to the database and exposing webhooks.

---

## 🛠️ Prerequisites

To run this solution locally or deploy it, you will need:

1. **.NET 9.0 SDK**: Ensure the `.NET 9 SDK` is installed.
2. **Redis**: An instance of Redis (used for Semantic Caching and Connection String caching).
3. **Azure Service Bus**: A namespace configured with topics/queues for claim routing.
4. **Azure OpenAI**: API keys and endpoint details for GPT-4o and GPT-4o-mini deployments.
5. **SQL Server**: Access to the environment and Custom Solution configuration databases (typically accessed via API proxy).
6. **Docker Desktop** (Optional): For running via containerization.

---

## 🚀 Step-by-Step Setup Guide

### 1. Clone and Restore
```bash
git clone <repository_url>
cd "CS_Agentic_AI Solution"
dotnet restore AutoQ.AgenticAI.sln
```

### 2. Configure Settings
You need to configure `appsettings.json` (or User Secrets) in both the `Api` and `Worker` projects.

**Key Configurations (`src/AutoQ.AgenticAI.Worker/appsettings.json`):**
```json
{
  "AzureOpenAI": {
    "Endpoint": "https://<your-resource>.openai.azure.com/",
    "ApiKey": "<YOUR_API_KEY>",
    "ChatDeploymentName": "gpt-4o",
    "MiniDeploymentName": "gpt-4o-mini"
  },
  "ServiceBus": {
    "ConnectionString": "Endpoint=sb://<your-namespace>.servicebus.windows.net/;"
  },
  "Redis": {
    "ConnectionString": "localhost:6379"
  },
  "QnxtApi": {
    "BaseUrl": "https://api.your-internal-qnxt-proxy.com"
  }
}
```

### 3. Running Dependencies via Docker Compose
If you are running locally, spin up Redis and SQL Server using the included Docker Compose file:
```bash
docker-compose up -d
```

### 4. Build and Run
You need to run both the API and the Worker simultaneously.

**Terminal 1 (Run the API):**
```bash
cd src/AutoQ.AgenticAI.Api
dotnet run
```

**Terminal 2 (Run the Worker):**
```bash
cd src/AutoQ.AgenticAI.Worker
dotnet run
```

---

## 💡 Usage Guide

### Claim Selection
Once the **Worker Service** starts, the `ClaimSelectionWorker` operates on a scheduled timer.
1. It queries the `Custom Solution DB` for active solutions.
2. It invokes the **SelectionAgent**.
3. The agent resolves the target Database using the **Environment API**.
4. The agent executes the specific Selection Stored Procedure (e.g., `usp_SelectClaims_CustomSolA`) via the **QNXT API Proxy**.
5. The retrieved claims are sent to the **QueueRouterAgent**, which packages them into `QueueEntry` messages and pushes them to Azure Service Bus.

### Claim Processing
Simultaneously, the `ClaimProcessingWorker` listens to Azure Service Bus subscriptions.
1. When a claim arrives, the **ProcessingAgent** picks it up.
2. **Cost Optimization**: The agent checks Redis for a Semantic Cache hit (has a functionally identical claim been processed recently?).
3. If no cache hit, the agent applies deterministic validation rules.
4. If AI reasoning is required, the **ModelRouter** determines whether the claim can be solved by `GPT-4o-mini` or requires `GPT-4o`.
5. The AI decides the outcome and builds parameters for the Processing Stored Procedure.
6. The SP is executed via the proxy, updating the claim in the database.
7. The **AuditAgent** logs the outcome, duration, and token usage to Application Insights.

---

## 💰 Token Cost Optimization Strategy

This architecture was designed explicitly to keep LLM token usage low and cost-effective:

- **No Direct SQL Queries:** LLMs are notorious for wasting tokens generating SQL. We restrict them to mapping outputs to predefined Stored Procedures via Plugins.
- **Semantic Caching:** We embed claim data into vectors and cache them in Redis. If the exact pattern repeats, the cache returns the stored decision instantly for 0 LLM tokens.
- **Model Router Tiering:** Simple, straightforward rules are routed to `gpt-4o-mini` (~10x cheaper). Only ambiguous, complex, or escalated scenarios invoke `gpt-4o`.
- **Deterministic Check Gateways:** Standard static rules are evaluated in standard C# code before an LLM is even invoked.
- **Progressive Disclosure:** Instead of loading full medical or financial histories upfront, prompt templates are kept brief. The LLM is provided with tools (Plugins) to fetch additional data *only* if the specific claim requires it.
