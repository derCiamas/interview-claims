# Claims settlement review

Review the open pull request as you would a production change. You have about
15 minutes; discuss correctness and production consequences with the interviewer.
You do not need to implement fixes.

## Context

The Angular application includes a search screen scaffold. The proposed change
adds live search by customer name using a local mock API for this exercise.

The proposed worker change handles `ClaimSubmitted` messages from an Azure
Service Bus queue.
The existing settlement policy approves claims up to 100,000 and rejects larger
ones. The stored claim is the source of truth for the amount. Messages can be
delivered more than once, and multiple messages may be processed concurrently.

The database and payout gateway in this exercise are local stand-ins for durable
storage and an external payment system. A scheduled payout represents a real
external side effect.

## Build

Requires the .NET 8 SDK. No Azure connection is required to build:

```sh
dotnet build ClaimService.sln
dotnet run --project validation/ClaimService.Validation.csproj
cd frontend/ClaimAgentApp
npm ci
npm run build
npm start
```

The validation command checks the settlement policy independently of the
message handler.

To run the worker with Azure Service Bus, set `ServiceBus__ConnectionString` and
`ServiceBus__QueueName`. If both settings are absent, the consumer is disabled.
Messages use subject `ClaimSubmitted` and the JSON contract in
`backend/ClaimService.Contracts/ClaimEvents.cs`.
