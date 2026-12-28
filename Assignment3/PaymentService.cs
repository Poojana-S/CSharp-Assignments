using Microsoft.Extensions.Logging;

namespace Assignment3;

public class GatewayBase
{
    public virtual string Authorize(PaymentRequest req)
    {
        // Simulate gateway timeout or hardware error for test cases
        if (req.TransactionId == "TXN-TIMEOUT")
            throw new PaymentException("PAY-GW-504", req.TransactionId, "Gateway timed out. Please retry.", "Socket timeout after 3000ms", isRetryable: true);

        if (req.TransactionId == "TXN-CRASH")
            throw new InvalidOperationException("Unexpected HSM hardware failure!");

        return $"AUTH-{req.TransactionId}-OK";
    }
}

public class StandardGateway : GatewayBase
{
    // Task 5: sealed override stops further subclasses from changing authorization logic
    public sealed override string Authorize(PaymentRequest req)
    {
        return base.Authorize(req);
    }
}

public class PaymentService
{
    private readonly ILogger<PaymentService> _logger;
    private readonly GatewayBase _gateway = new StandardGateway();

    public PaymentService(ILogger<PaymentService> logger)
    {
        _logger = logger;
    }

    // Task 1: Refactored from old if-else chain into a switch expression with pattern matching
    public void ValidatePayment(PaymentRequest req)
    {
        PaymentException? error = req switch
        {
            { TransactionId: null or "" } =>
                new ValidationException(req.TransactionId ?? "", "TransactionId", "Transaction ID is required.", "Empty TransactionId"),

            { Amount: <= 0 } =>
                new ValidationException(req.TransactionId, "Amount", "Amount must be greater than zero.", $"Invalid amount {req.Amount}"),

            { Currency: not ("INR" or "USD") } =>
                new ValidationException(req.TransactionId, "Currency", "Currency not supported.", $"Unsupported currency {req.Currency}"),

            { Method: "UPI", IsInternational: true } =>
                new ValidationException(req.TransactionId, "Method", "UPI is not allowed for international payments.", "NPCI rule violation"),

            { AccountTier: "Standard", Amount: > 50000 } =>
                new LimitExceededException(req.TransactionId, req.Amount, 50000m, "Standard account limit is 50,000.", $"Attempted {req.Amount} > 50000"),

            { Method: "UPI", Amount: > 100000 } =>
                new LimitExceededException(req.TransactionId, req.Amount, 100000m, "UPI max limit is 1,00,000.", $"UPI {req.Amount} > 100000"),

            _ => null
        };

        if (error != null)
            throw error;
    }

    // Task 4: Multiple catch blocks in order + exception filter (when) + finally resource cleanup
    public PaymentResult ProcessPayment(PaymentRequest req)
    {
        bool connectionOpen = false;

        try
        {
            connectionOpen = true; // pretend we opened a payment gateway connection
            ValidatePayment(req);

            string authCode = _gateway.Authorize(req);
            var receipt = new FinalReceipt(req.TransactionId, authCode);

            _logger.LogInformation("Payment {TxId} approved. AuthCode={AuthCode}", receipt.TransactionId, receipt.AuthCode);
            return new PaymentResult(true, "OK", "Payment approved.");
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning("Validation failed for {TxId} on {Field}: {Msg}", ex.TransactionId, ex.FieldName, ex.Message);
            return new PaymentResult(false, ex.ErrorCode, ex.UserSafeMessage);
        }
        catch (LimitExceededException ex)
        {
            _logger.LogWarning("Limit exceeded for {TxId}: {Attempted}/{Allowed}", ex.TransactionId, ex.AttemptedAmount, ex.AllowedLimit);
            return new PaymentResult(false, ex.ErrorCode, ex.UserSafeMessage);
        }
        catch (PaymentException ex) when (ex.IsRetryable) // exception filter for retryable errors
        {
            _logger.LogWarning(ex, "Retryable gateway error for {TxId}: {Code}", ex.TransactionId, ex.ErrorCode);
            return new PaymentResult(false, ex.ErrorCode, ex.UserSafeMessage + " (Auto-retry eligible)");
        }
        catch (PaymentException ex)
        {
            _logger.LogError(ex, "Non-retryable payment error for {TxId}", ex.TransactionId);
            return new PaymentResult(false, ex.ErrorCode, ex.UserSafeMessage);
        }
        finally
        {
            // Always release gateway connection even if an exception happens
            if (connectionOpen)
            {
                connectionOpen = false;
                _logger.LogDebug("Closed gateway connection for {TxId}.", req.TransactionId);
            }
        }
    }
}

// Task 3: Global entry-point exception handler
public static class GlobalExceptionHandler
{
    public static string RunSafely(Action work, ILogger logger)
    {
        try
        {
            work();
            return "OK";
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Unhandled system crash at entry point!");
            return "PAY-SYS-500";
        }
    }
}
