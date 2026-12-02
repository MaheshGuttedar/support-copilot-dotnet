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

## Getting started
**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download), [Docker Desktop](https://www.docker.com/products/docker-desktop/), Git, and (later) Node.js for the Angular app.

1. Clone the repo
```
git clone https://github.com/MaheshGuttedar/support-copilot-dotnet.git
cd support-copilot-dotnet
```
2. Start Kafka and Qdrant
```
docker compose up -d
```
3. Run the ingest API
```
dotnet run --project src/Ticket.Api
```
4. Send a test ticket (use the port shown in the console)
```
curl -X POST http://localhost:5000/tickets -H "Content-Type: application/json" -d '{"customer":"Asha","subject":"Refund","body":"My order has not arrived"}'
```
You should get `202 Accepted` with a ticket id, and the message lands on the Kafka topic `tickets`.

## Where to start building
Work through the milestones below in order. Start with milestone 1: create `src/Ticket.Worker` (a .NET Worker Service) that consumes the `tickets` topic, retries failures, and sends bad messages to `tickets.dlq`.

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
