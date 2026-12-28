# Assignment 2 – Vehicle Rental System

## Class Diagram
```mermaid
classDiagram
    class Vehicle {
        <<abstract>>
        +string Model
        +decimal DailyRate*
        +decimal LateFee(int days)
        +string GetInsuranceInfo()
    }
    class Car {
        +decimal DailyRate
        +decimal LateFee(int days)
        +new string GetInsuranceInfo()
    }
    class Bike {
        +decimal DailyRate
        +decimal LateFee(int days)
    }
    class Van {
        +decimal DailyRate
        +decimal LateFee(int days)
    }
    class Customer {
        +string Name
        +string LicenseNo
    }
    class Rental {
        +Vehicle Vehicle
        +Customer Customer
        +Money CalculateTotal()
    }
    Vehicle <|-- Car
    Vehicle <|-- Bike
    Vehicle <|-- Van
    Rental o-- Vehicle : has-a
    Rental o-- Customer : has-a
```

## Notes

### 1. Method Hiding (`new`) vs Overriding (`override`)
- `override` replaces the base method in the virtual method table, so calling through a `Vehicle` variable still executes `Car.LateFee`.
- `new` hides the base method based on the **variable's declared type**: calling `GetInsuranceInfo()` on a `Vehicle` variable calls `Vehicle.GetInsuranceInfo()`, whereas calling it on a `Car` variable calls `Car.GetInsuranceInfo()`.

### 2. Composition vs Inheritance
- **Inheritance (`is-a`)**: `Car`, `Bike`, and `Van` inherit from `Vehicle` because they *are* vehicles and share `Model`, `DailyRate`, and `LateFee`.
- **Composition (`has-a`)**: `Rental` is *not* a `Vehicle` or a `Customer`—it *has* a `Vehicle` and a `Customer`. Composition keeps `Rental` flexible so any `Vehicle` subtype can be swapped in without rigid inheritance chains.

### 3. Dispose Pattern & Finalizer
- `Dispose()` cleans up managed resources (`StreamWriter`) immediately when a `using` block ends, and calls `GC.SuppressFinalize(this)` so the GC skips the finalizer.
- The finalizer (`~RentalReceiptWriter()`) acts as a backup safety net calling `Dispose(false)` (only unmanaged cleanup) if a caller forgets to dispose.

### 4. God Class Refactoring
- Applied the **Single Responsibility Principle (SRP)**: split `RentalGodClass` into `RentalPriceCalculator`, `InvoiceFormatter`, and `RentalFileSaver`.
