using System.Collections.Concurrent;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Assignment6;

// Simple simulated transactional store used automatically if LocalDB/SQL Server is unavailable
public class LocalBankStore
{
    private readonly ConcurrentDictionary<int, decimal> _accounts = new();
    private readonly object _txLock = new();

    public LocalBankStore()
    {
        _accounts[1] = 100000m;
        _accounts[2] = 50000m;
    }

    public decimal GetBalance(int id) => _accounts.GetValueOrDefault(id);

    public async Task<string> TransferWithSimulatedTxAsync(int fromId, int toId, decimal amount, CancellationToken ct)
    {
        await Task.Delay(25, ct); // simulate DB roundtrip

        lock (_txLock)
        {
            ct.ThrowIfCancellationRequested();

            decimal oldFrom = _accounts[fromId];
            if (toId == 999 || !_accounts.ContainsKey(toId))
                throw new InvalidOperationException($"Target account {toId} is frozen/invalid!");

            decimal oldTo = _accounts[toId];

            try
            {
                // Debit step
                if (amount <= 0) throw new ArgumentException("Amount must be positive.");
                if (oldFrom < amount) throw new InvalidOperationException($"Insufficient funds in account {fromId}.");

                _accounts[fromId] = oldFrom - amount;
                _accounts[toId] = oldTo + amount;
                return $"Committed {amount:N2} ({fromId} -> {toId})";
            }
            catch
            {
                // Rollback to pre-transaction snapshot
                _accounts[fromId] = oldFrom;
                _accounts[toId] = oldTo;
                throw;
            }
        }
    }
}

public class BankTransferService
{
    private readonly string _connectionString;
    private readonly LocalBankStore _fallbackStore = new();
    private bool _sqlAvailable;

    public BankTransferService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task CheckSqlServerAsync()
    {
        try
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            _sqlAvailable = true;
        }
        catch
        {
            _sqlAvailable = false;
        }
    }

    // Task 2: Explicit SqlTransaction with Serializable isolation level + rollback on any failure
    public async Task<string> TransferAsync(int fromId, int toId, decimal amount, CancellationToken ct = default)
    {
        if (!_sqlAvailable)
        {
            return await _fallbackStore.TransferWithSimulatedTxAsync(fromId, toId, amount, ct).ConfigureAwait(false);
        }

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct).ConfigureAwait(false);

        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync(IsolationLevel.Serializable, ct).ConfigureAwait(false);

        try
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive.");

            await using var debitCmd = new SqlCommand(
                "UPDATE Accounts SET Balance = Balance - @amt WHERE Id = @id AND Balance >= @amt", conn, tx);
            debitCmd.Parameters.AddWithValue("@amt", amount);
            debitCmd.Parameters.AddWithValue("@id", fromId);

            int rows = await debitCmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
            if (rows == 0)
                throw new InvalidOperationException($"Insufficient balance in account {fromId}.");

            if (toId == 999)
                throw new InvalidOperationException("Target account 999 does not exist.");

            await using var creditCmd = new SqlCommand(
                "UPDATE Accounts SET Balance = Balance + @amt WHERE Id = @id", conn, tx);
            creditCmd.Parameters.AddWithValue("@amt", amount);
            creditCmd.Parameters.AddWithValue("@id", toId);
            await creditCmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);

            await tx.CommitAsync(ct).ConfigureAwait(false);
            return $"SQL Committed {amount:N2} ({fromId} -> {toId})";
        }
        catch
        {
            // Roll back the SQL transaction on any failure
            await tx.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    public decimal GetFallbackBalance(int id) => _fallbackStore.GetBalance(id);
}
