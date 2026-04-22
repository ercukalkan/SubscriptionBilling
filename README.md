# Subscription Billing System

A subscription billing API built with **.NET 9**, **Domain-Driven Design (DDD)**, and **Clean Architecture**.

## Architecture

```
SubscriptionBilling.Domain          Core business logic — aggregates, value objects, domain events
SubscriptionBilling.Application     Use cases — CQRS commands/queries, event handlers, background job
SubscriptionBilling.Infrastructure  EF Core (in-memory), repositories, background service
SubscriptionBilling.API             Minimal API endpoints, Swagger UI
```

## Domain Concepts

| Aggregate      | Responsibility                                                           |
| -------------- | ------------------------------------------------------------------------ |
| `Customer`     | Holds identity, contact info, and subscription references                |
| `Subscription` | Manages billing lifecycle (Active → Cancelled/Expired)                   |
| `Invoice`      | Records a billing charge; transitions Draft → Issued → Paid/Overdue/Void |

### Key Business Rules

- Creating a subscription automatically issues the first invoice (via `SubscriptionActivatedEvent`)
- Each billing cycle renewal generates a new invoice (via `BillingCycleCompletedEvent`)
- Cancelling a subscription voids any outstanding draft invoices
- An invoice cannot be paid twice (invariant enforced in the domain)

## Running Locally

```bash
cd SubscriptionBilling.API
dotnet run
```

Swagger UI: [http://localhost:5032](http://localhost:5032)

## API Endpoints

| Method   | Route                     | Description                                  |
| -------- | ------------------------- | -------------------------------------------- |
| `POST`   | `/api/customers`          | Create a customer                            |
| `GET`    | `/api/customers/{id}`     | Get a customer                               |
| `POST`   | `/api/subscriptions`      | Create a subscription (issues first invoice) |
| `DELETE` | `/api/subscriptions/{id}` | Cancel a subscription                        |
| `GET`    | `/api/invoices/{id}`      | Get an invoice                               |
| `POST`   | `/api/invoices/{id}/pay`  | Pay an invoice                               |

## Background Job

`BillingCycleBackgroundJob` runs on a configurable interval (default: daily) and advances all active subscriptions whose `NextBillingDate` has passed, generating renewal invoices automatically.

Configure the interval in `appsettings.json`:

```json
"BillingJob": {
  "IntervalSeconds": 86400
}
```

## Tech Stack

- .NET 9 Minimal API
- MediatR (CQRS + domain event dispatch)
- Entity Framework Core (in-memory — no setup required)
- Swashbuckle / Swagger UI
- xUnit (domain unit tests)
