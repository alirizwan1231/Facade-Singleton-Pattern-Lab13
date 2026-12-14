# Lab 13 — Facade and Singleton Design Patterns in C#

Software Modeling Technologies (LAB) — Ali Rizwan (25-ST-020)

Two design patterns are implemented in this console application:

- **Singleton** (`Logger.cs`): only one `Logger` object can exist. The constructor is
  private and the shared object is accessed through `Logger.Instance`.
- **Facade** (`OrderFacade.cs`): one simple `OrderFacade.PlaceOrder()` method hides
  three subsystem classes — `InventoryService`, `PaymentService` and `ShippingService` —
  and runs them in the correct order.

## How to run
```
dotnet run
```
