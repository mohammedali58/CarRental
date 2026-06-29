#  Car Rental

A clean and extensible **.NET 8** implementation of a simple car rental system.

The solution demonstrates object-oriented design, SOLID principles, dependency injection, the Strategy Pattern, and unit testing while keeping the implementation intentionally simple and focused.

---

# Features

* Register vehicle pickup
* Register vehicle return
* Vehicle pricing based on category
* Strategy Pattern for pricing calculations
* Dependency Injection
* Domain-driven validation
* Interactive Console Application
* Comprehensive Unit Tests

---

# Solution Structure

```text
CarRental
│
├── src
│   ├── CarRental.Domain
│   │   ├── Entities
│   │   ├── Enums
│   │   ├── Exceptions
│   │   ├── Interfaces
│   │   └── Services
│   │
│   ├── CarRental.Application
│   │   ├── Interfaces
│   │   └── Services
│   │
│   └── CarRental.Console
│
└── tests
    └── CarRental.Tests
```

---

# High-Level Architecture

```text
                           +----------------------+
                           |   Console Project    |
                           | Program / Menu (UI)  |
                           +----------+-----------+
                                      |
                                      v
                           +----------------------+
                           |    IRentalService    |
                           +----------+-----------+
                                      |
                                      v
                           +----------------------+
                           |    RentalService     |
                           | Application Layer    |
                           +----------+-----------+
                                      |
                   +------------------+------------------+
                   |                                     |
                   v                                     v
      +--------------------------+         +---------------------------+
      |  Rental (Domain Entity)  |         |   IPriceCalculator        |
      +--------------------------+         +-------------+-------------+
                                                        |
                             +--------------------------+---------------------------+
                             |                          |                           |
                             v                          v                           v
                +----------------------+    +----------------------+    +----------------------+
                | SmallCarCalculator   |    | CombiCalculator      |    | TruckCalculator      |
                +----------------------+    +----------------------+    +----------------------+
```

---

# Project Responsibilities

| Project                   | Responsibility                                                      |
| ------------------------- | ------------------------------------------------------------------- |
| **CarRental.Domain**      | Business entities, validation, pricing strategies and domain rules. |
| **CarRental.Application** | Coordinates business use cases.                                     |
| **CarRental.Console**     | User interaction and dependency injection configuration.            |
| **CarRental.Tests**       | Unit tests for business logic and pricing.                          |

---

# Design Decisions

## Strategy Pattern

Vehicle pricing is implemented using the Strategy Pattern.

Each vehicle category has its own implementation of `IPriceCalculator`.

```text
IPriceCalculator
    │
    ├── SmallCarPriceCalculator
    ├── CombiPriceCalculator
    └── TruckPriceCalculator
```

This makes the application easy to extend by simply adding another pricing strategy without modifying the existing business logic.

This design follows the **Open/Closed Principle**.

---

## Dependency Injection

The application uses Microsoft's built-in dependency injection container.

All services depend on abstractions rather than concrete implementations.

```text
IRentalService
        │
        ▼
RentalService

IPriceCalculator
        │
        ▼
SmallCarPriceCalculator
CombiPriceCalculator
TruckPriceCalculator
```

---

## Domain Model

The `Rental` entity owns its state and protects its business invariants.

Examples include:

* Rental cannot be returned twice.
* Return date cannot be before pickup date.
* Meter reading cannot decrease.
* Internal state cannot be modified directly.

---

## Error Handling

Expected business rule violations throw `BusinessException`.

Unexpected exceptions are allowed to bubble up, making failures explicit during development.

---

# Pricing Rules

| Category  | Formula                                                     |
| --------- | ----------------------------------------------------------- |
| Small Car | Base Day Rental × Days                                      |
| Combi     | (Base Day Rental × Days × 1.3) + (Base KM Price × KM)       |
| Truck     | (Base Day Rental × Days × 1.5) + (Base KM Price × KM × 1.5) |

---

# Assumptions

The following assumptions were made during implementation.

* Booking numbers are unique.
* Same-day rental counts as one rental day.
* Meter readings cannot decrease.
* Data is stored in memory.
* Pricing formulas are provided externally.
* The console application is intended as a demonstration client.

---

# Running the Application

Restore packages

```bash
dotnet restore
```

Build

```bash
dotnet build
```

Run

```bash
dotnet run --project src/CarRental.Console
```

---

# Running Tests

```bash
dotnet test
```

---

# Testing

The solution contains unit tests covering:

* Pricing strategies
* Rental entity
* Rental service
* Validation rules
* Business exceptions
* Happy path scenarios
* Error scenarios

---

# Technologies

* .NET 8
* C#
* xUnit
* FluentAssertions
* Microsoft.Extensions.DependencyInjection

---

# SOLID Principles

The implementation follows the SOLID principles.

### Single Responsibility Principle

Each class has a single well-defined responsibility.

### Open/Closed Principle

New vehicle categories can be introduced by implementing a new pricing strategy without modifying existing code.

### Liskov Substitution Principle

All pricing strategies are interchangeable through the `IPriceCalculator` abstraction.

### Interface Segregation Principle

Consumers depend only on the abstractions they require.

### Dependency Inversion Principle

Application services depend on abstractions instead of concrete implementations.

---

# Future Improvements

Potential future enhancements include:

* Persistent storage
* Repository pattern
* REST API
* Configuration-based pricing
* Logging
* Docker support
* CI/CD pipeline
* Database integration

---

# Why this Architecture?

The assignment explicitly mentions that additional vehicle categories may be introduced in the future.

To satisfy this requirement, pricing logic was implemented using the Strategy Pattern.

Adding a new vehicle category requires only:

1. Implementing a new `IPriceCalculator`.
2. Registering it with dependency injection.

