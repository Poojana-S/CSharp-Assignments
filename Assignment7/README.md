# Assignment 7 – Banking Utilities Modernisation

## Migration Note
1. **Extension Members (C# 14)**:
   - Converted `LegacyMoneyExtensions`, `LegacyAccountExtensions`, and `LegacyBatchExtensions` from `this`-parameter static methods into `extension(...)` blocks (`MoneyExtensions`, `AccountExtensions`, `BatchExtensions`).
   - Added extension properties (`IsPositiveAmount`, `IsValidAccount`, `TotalAmount`) and static extension properties (`decimal.DefaultMinimum`, `string.BankCode`, `IEnumerable<decimal>.EmptyBatch`).
   - Existing callers using `.FormatInr()` and `.MaskAccount()` continue to compile without changes.
2. **Collection Expressions & Spread (`..`)**:
   - Replaced `new List<decimal>()` + `AddRange(...)` boilerplate with `[.. morning, 500m, .. evening]`.
3. **Lambda Parameter Modifiers (`ref`, `in`, `out`)**:
   - Used in `FeeCalculatorDelegate` when we want to mutate a value-type variable in-place (`ref`), avoid copying a large struct (`in`), or return an extra computed value (`out`) without allocating a tuple.
4. **Unbound Generic `nameof`**:
   - Used `nameof(Dictionary<,>)` and `nameof(List<>)` cleanly without needing dummy type arguments.
