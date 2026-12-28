# Assignment 6 – Bank Transfer Service

## Timing & Concurrency Summary
| Scenario | Result / Timing | Notes |
|---|---|---|
| `Parallel.For` (unsafe `++`) | `< 100,000` (race condition) | Lost updates due to non-atomic read-modify-write |
| `Parallel.For` with `lock` | `100,000` (exact) | Mutual exclusion protects shared variable |
| `Parallel.For` with `Interlocked` | `100,000` (exact) | Lock-free atomic CPU instruction |
| 20 Concurrent `TransferAsync` (`Task.WhenAll`) | ~25–60 ms (`18/20` succeeded) | Each transfer opens its own connection; `allTask.Exception.InnerExceptions` captures both failures |

## Rollback Evidence
- Account 1 started at `100,000.00` and Account 2 at `50,000.00`.
- Transfer to invalid account `999` (`5,000.00`) threw mid-transaction and triggered `RollbackAsync()` (or local snapshot rollback when SQL Server/LocalDB is offline).
- After rollback, Account 1 remained `100,000.00`.

## Deadlock & `ConfigureAwait(false)` Note
- Blocking with `.Result` or `.Wait()` on a single-threaded `SynchronizationContext` (like WinForms/WPF/legacy ASP.NET) causes a deadlock when the awaited `Task` tries to post its continuation back onto the blocked thread.
- Using `async`/`await` all the way avoids blocking; `ConfigureAwait(false)` tells library code not to capture the caller's `SynchronizationContext`.
