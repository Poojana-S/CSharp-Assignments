namespace Assignment3;

public record PaymentRequest(
    string TransactionId,
    decimal Amount,
    string Currency,
    string Method,     // "UPI", "Card", "NetBanking"
    string AccountTier,// "Standard", "Premium"
    bool IsInternational
);

public record PaymentResult(bool Success, string Code, string Message);

// Task 2: Custom exception hierarchy with context data + user-safe message
public class PaymentException : Exception
{
    public string ErrorCode { get; }
    public string TransactionId { get; }
    public string UserSafeMessage { get; }
    public bool IsRetryable { get; }

    public PaymentException(
        string errorCode,
        string transactionId,
        string userSafeMessage,
        string internalDetails,
        bool isRetryable = false,
        Exception? inner = null)
        : base(internalDetails, inner)
    {
        ErrorCode = errorCode;
        TransactionId = transactionId;
        UserSafeMessage = userSafeMessage;
        IsRetryable = isRetryable;

        // Add context into Exception.Data dictionary too
        Data["ErrorCode"] = errorCode;
        Data["TransactionId"] = transactionId;
    }
}

public class ValidationException : PaymentException
{
    public string FieldName { get; }

    public ValidationException(string txId, string fieldName, string userSafeMessage, string internalDetails)
        : base("PAY-VAL-400", txId, userSafeMessage, internalDetails)
    {
        FieldName = fieldName;
        Data["FieldName"] = fieldName;
    }
}

public class LimitExceededException : PaymentException
{
    public decimal AttemptedAmount { get; }
    public decimal AllowedLimit { get; }

    public LimitExceededException(string txId, decimal attempted, decimal allowed, string userSafeMessage, string internalDetails)
        : base("PAY-LIM-422", txId, userSafeMessage, internalDetails)
    {
        AttemptedAmount = attempted;
        AllowedLimit = allowed;
        Data["AttemptedAmount"] = attempted;
        Data["AllowedLimit"] = allowed;
    }
}

// Task 5: Sealed class - represents final immutable receipt, should not be inherited/changed
public sealed class FinalReceipt
{
    public string TransactionId { get; }
    public string AuthCode { get; }
    public DateTime PaidAt { get; }

    public FinalReceipt(string txId, string authCode)
    {
        TransactionId = txId;
        AuthCode = authCode;
        PaidAt = DateTime.Now;
    }
}
