using System.Diagnostics;
using Assignment6;

Console.WriteLine("=== ASSIGNMENT 6: BANK TRANSFER SERVICE ===\n");

// Task 1: Race condition with Parallel.For -> fix with lock and Interlocked
Console.WriteLine("--- Task 1: Race Condition vs lock vs Interlocked ---");
long unsafeBalance = 0;
Parallel.For(0, 100_000, _ =>
{
    unsafeBalance++; // NOT atomic! Threads overwrite each other
});
Console.WriteLine($"Unsafe Parallel.For balance    : {unsafeBalance} (Expected: 100000)");

long lockBalance = 0;
object balLock = new();
Parallel.For(0, 100_000, _ =>
{
    lock (balLock)
    {
        lockBalance++;
    }
});
Console.WriteLine($"Fixed with lock balance        : {lockBalance}");

long interlockedBalance = 0;
Parallel.For(0, 100_000, _ =>
{
    Interlocked.Increment(ref interlockedBalance);
});
Console.WriteLine($"Fixed with Interlocked balance : {interlockedBalance}");

// Task 2: TransferAsync with SqlTransaction + rollback evidence
Console.WriteLine("\n--- Task 2: TransferAsync & Rollback Evidence ---");
string connStr = "Server=(localdb)\\MSSQLLocalDB;Database=BankDemo;Trusted_Connection=True;Connect Timeout=2;";
var service = new BankTransferService(connStr);
await service.CheckSqlServerAsync();

Console.WriteLine($"Before failed transfer -> Acc1={service.GetFallbackBalance(1):N2}, Acc2={service.GetFallbackBalance(2):N2}");
try
{
    // Target account 999 fails after debiting Acc1, so rollback must restore Acc1!
    await service.TransferAsync(1, 999, 5000m);
}
catch (Exception ex)
{
    Console.WriteLine($"Transfer rolled back due to error: {ex.Message}");
}
Console.WriteLine($"After rollback         -> Acc1={service.GetFallbackBalance(1):N2}, Acc2={service.GetFallbackBalance(2):N2}");

// Task 3: Task.WhenAll running 20 concurrent transfers + handling multiple exceptions
Console.WriteLine("\n--- Task 3: 20 Concurrent Transfers with Task.WhenAll ---");
var sw = Stopwatch.StartNew();
var transferTasks = new List<Task<string>>();

for (int i = 1; i <= 20; i++)
{
    // Make transfer #5 and #15 intentionally fail to demonstrate multi-exception handling
    int target = (i == 5 || i == 15) ? 999 : 2;
    transferTasks.Add(service.TransferAsync(1, target, 100m));
}

Task<string[]> allTask = Task.WhenAll(transferTasks);
try
{
    await allTask;
}
catch
{
    // Task.WhenAll only rethrows the first exception when awaited,
    // so inspect allTask.Exception.InnerExceptions to see ALL failures!
    if (allTask.Exception != null)
    {
        Console.WriteLine($"Caught {allTask.Exception.InnerExceptions.Count} failures from batch:");
        foreach (var inner in allTask.Exception.InnerExceptions)
        {
            Console.WriteLine($"  - {inner.Message}");
        }
    }
}
sw.Stop();
int succeeded = transferTasks.Count(t => t.IsCompletedSuccessfully);
Console.WriteLine($"Batch finished in {sw.ElapsedMilliseconds} ms | Succeeded={succeeded}/20 | Acc1={service.GetFallbackBalance(1):N2}, Acc2={service.GetFallbackBalance(2):N2}");

// Task 4: Sync-over-async deadlock risk vs Async-all-the-way + ConfigureAwait(false)
Console.WriteLine("\n--- Task 4: Deadlock Risk vs Async-All-The-Way ---");
async Task<string> FetchRateAsync(bool useConfigureAwaitFalse)
{
    await Task.Delay(30).ConfigureAwait(useConfigureAwaitFalse);
    return "INR/USD = 84.50";
}

// Safe async-all-the-way call
string rate = await FetchRateAsync(useConfigureAwaitFalse: true);
Console.WriteLine($"Async-all-the-way succeeded: {rate}");
Console.WriteLine("Note: Calling .Result or .Wait() on a UI/ASP.NET SynchronizationContext thread deadlocks if await tries to resume on that blocked thread. ConfigureAwait(false) resumes on a thread pool thread instead.");

// Task 5: Cooperative cancellation and timeout using CancellationTokenSource
Console.WriteLine("\n--- Task 5: CancellationTokenSource Timeout ---");
using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));
try
{
    for (int step = 1; step <= 5; step++)
    {
        cts.Token.ThrowIfCancellationRequested();
        Console.WriteLine($"  Processing batch step {step}...");
        await Task.Delay(30, cts.Token);
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("Operation cancelled cleanly because 50 ms timeout elapsed!");
}
