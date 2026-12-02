# Support Copilot (.NET)

Real-time, event-driven AI copilot for support tickets, built with .NET, Kafka, RAG and an AI agent.

> Status: work in progress. Milestones are tracked below.

## What it does
1. Tickets arrive through `Ticket.Api` and are published to Kafka (`tickets`).
2. `Ticket.Worker` consumes them with retries and a dead-letter topic (`tickets.dlq`).
3. `Copilot.Agent` retrieves related knowledge (RAG), then drafts a reply with an AI agent that can call tools.
4. A human approves or edits the draft in the Angular dashboard, streamed live over SignalR.

## Architecture
```
Client -> Ticket.Api -> Kafka(tickets) -> Ticket.Worker -> Copilot.Agent -> Realtime.Hub -> Angular UI
                                              |                 |
                                         tickets.dlq        Vector store
```

## Tech
C#, .NET, ASP.NET Core, Kafka, Qdrant (vector store), Microsoft Agent Framework, SignalR, Angular, Docker, Kubernetes, CI/CD, OpenTelemetry.

## Run locally
```
docker compose up -d      # Kafka + Qdrant
dotnet run --project src/Ticket.Api
```

## Milestones
- [ ] 1. Ingest API and Kafka pipeline with retries and dead-letter topic
- [ ] 2. RAG over a public document set
- [ ] 3. Agent with tool calling and human approval
- [ ] 4. Angular live dashboard (SignalR)
- [ ] 5. Kubernetes deployment, CI/CD, tracing, token and cost tracking
- [ ] 6. Evaluation set (30-50 tickets) and results in `docs/`

## Design decisions
Add here: why retries plus a dead-letter topic, how duplicate messages are handled, why this vector store, cost and latency per ticket.

## Data
Only public or self-written sample data. No client data or code.
