# Real Bank Agentic AI System — High-Level Architecture

This diagram shows a production-oriented target architecture for an agentic banking system. It extends ABS's current CoordinatorAgent → specialist agents → MCP servers → banking APIs flow with bank-grade edge security, authorization, privacy controls, observability, evaluation, and shared session state.

```mermaid
flowchart TD
	Customer["Customer / User Interface<br/>(chat)"]
	Edge["Edge Layer<br/>WAF · DDoS protection · rate limits · API gateway"]
	IdP["Bank Identity Provider<br/>authentication · MFA · token issuance"]
	API["Banking Agent API"]

	subgraph AgentRuntime["Agent Runtime / Orchestration Boundary"]
		Coordinator["Coordinator Agent"]
		AccountsAgent["Accounts Agent"]
		TransactionsAgent["Transactions Agent"]
		ServicesAgent["Services Agent"]
	end

	Authorization["Authorization / Policy Enforcement<br/>customer · account · action scope"]
	Redaction["PII Detection and Redaction"]
	LLM["Approved Model Runtime<br/>self-hosted or third-party LLM"]
	Evaluation["Agent Evaluation and Safety Checks"]
	Session["Session Store<br/>conversation history · short-lived shared state"]

	subgraph MCP["MCP Integration Boundary"]
		AccountsMCP["Accounts MCP Server"]
		TransactionsMCP["Transactions MCP Server"]
		ServicesMCP["Services MCP Server"]
	end

	subgraph Banking["Banking Systems / Domain APIs"]
		AccountsAPI["Accounts API<br/>balance enquiry · account details"]
		TransactionsAPI["Transactions API<br/>transaction details · statements"]
		ServicesAPI["Services API<br/>service catalogue · requests"]
	end

	Observability["Observability<br/>prompts · agent/tool calls · latency · errors · resource usage"]
	Cost["Cost and Usage Tracker"]

	Customer --> Edge
	Edge --> API
	Edge -. authenticate .-> IdP
	IdP -. signed identity .-> API
	API --> Redaction
	Redaction --> Coordinator

	Coordinator <--> LLM
	Coordinator <--> Session
	Coordinator --> Authorization
	Authorization --> AccountsAgent
	Authorization --> TransactionsAgent
	Authorization --> ServicesAgent

	AccountsAgent --> AccountsMCP
	TransactionsAgent --> TransactionsMCP
	ServicesAgent --> ServicesMCP
	AccountsMCP --> AccountsAPI
	TransactionsMCP --> TransactionsAPI
	ServicesMCP --> ServicesAPI

	Coordinator --> Evaluation
	Evaluation -. allow safe response .-> API

	API -. telemetry .-> Observability
	Coordinator -. telemetry .-> Observability
	AccountsAgent -. telemetry .-> Observability
	TransactionsAgent -. telemetry .-> Observability
	ServicesAgent -. telemetry .-> Observability
	Observability --> Cost
```

## Request and control flow

1. The customer sends a chat request through the edge layer. The edge applies perimeter protections such as WAF rules, DDoS mitigation, and rate limits.
2. The bank identity provider authenticates the customer. The API validates the resulting identity and passes trusted customer context downstream; credentials and tokens are not sent to the model.
3. The API applies input controls and PII redaction before forwarding the request to the coordinator. Redaction should preserve only the minimum context needed to answer the request.
4. The coordinator uses the approved model runtime to select one or more specialist agents. Conversation history and short-lived inter-agent state are stored in the session store with customer-scoped access and retention limits.
5. Authorization and policy enforcement validate each proposed action and data access against the authenticated customer's permissions. Authorization is enforced outside the LLM; a model decision is never an authorization decision.
6. A specialist calls only its domain's MCP server. MCP servers validate inputs and call the corresponding domain API. Sensitive or state-changing banking operations require explicit authorization, appropriate confirmation, and auditable controls; read-only tools must not imply that an operation was completed.
7. Evaluation and safety checks inspect the agent response before it is returned. The API returns the approved response to the customer.
8. The API, coordinator, specialists, and tool boundary emit privacy-aware telemetry for prompt/tool activity, latency, failures, and resource usage. The cost tracker consumes usage signals. Logs must avoid retaining unnecessary raw prompts, credentials, or PII.

## ABS implementation mapping

| Architecture component | ABS mapping / status |
|---|---|
| Banking Agent API and coordinator | `ABS.Agents.API`, `ChatsFacade`, and `CoordinatorAgent` |
| Domain specialists | `AccountsAgent`, `TransactionsAgent`, and `ServicesAgent` |
| MCP integration | Accounts, Transactions, and Services MCP servers and their domain-specific tools |
| Banking domain APIs | Accounts, Transactions, and Services APIs |
| Model runtime | Gemini through `IChatClient`; provider choice is configurable in the agent infrastructure |
| Edge security, bank identity integration, authorization policy enforcement, PII redaction, response evaluation, session store, and cost tracking | Production architecture capabilities shown here; these require dedicated implementation and operational configuration where not already provided by the deployment environment |
| Observability | Application logging and hosting telemetry can provide a base; production prompt/tool tracing and privacy controls need to be explicitly configured |

This is a high-level target architecture, not a claim that every security and operations component in the diagram is already implemented in the ABS repository. Each deployment should define its controls, data retention, model approval, and regulatory requirements with the bank's security and compliance teams.
