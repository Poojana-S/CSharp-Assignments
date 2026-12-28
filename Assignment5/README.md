# Assignment 5 – Sales Analytics with LINQ

## C# LINQ vs SQL Server Results Comparison
*(Using the Day 6 sales dataset: 5 orders across Jan–Feb 2026)*

| Metric | C# LINQ Result | SQL Server Equivalent Result | Match? |
|---|---|---|---|
| Revenue: Electronics | `17,800.00` | `17800.00` | Yes |
| Revenue: Furniture | `8,500.00` | `8500.00` | Yes |
| Revenue: Accessories | `2,400.00` | `2400.00` | Yes |
| Revenue: Stationery | `1,100.00` | `1100.00` | Yes |
| Top 1 Customer | `Meera (15,100.00)` | `Meera (15100.00)` | Yes |
| HighValue Orders (>= 5000) | `2` (`102`, `104`) | `2` (`102`, `104`) | Yes |
| Month-wise: 2026-01 | `17,700.00` | `17700.00` | Yes |
| Month-wise: 2026-02 | `12,100.00` | `12100.00` | Yes |
| Repeat Customers | `Aarav (2), Meera (2)` | `Aarav (2), Meera (2)` | Yes |
| Average Basket | `5,960.00` | `5960.00` | Yes |

## Reconciliation Note
- **Average / Division Rounding**: C# `decimal` retains full precision unless `Math.Round(..., 2)` is called, whereas SQL Server `AVG(DECIMAL(10,2))` can return extra decimal scale (`5960.000000`). Rounding to 2 decimal places aligns both.
- **String Casing**: C# `GroupBy` defaults to case-sensitive (`Ordinal`) comparison, while SQL Server default collation (`SQL_Latin1_General_CP1_CI_AS`) is case-insensitive. Using `StringComparer.OrdinalIgnoreCase` in C# prevents split groups if category casing differs.
- **`CountBy` / `AggregateBy` vs `GroupBy`**: `CountBy` and `AggregateBy` compute counts/aggregations directly into key-value pairs without allocating `IGrouping<TKey, TElement>` objects for each group.
