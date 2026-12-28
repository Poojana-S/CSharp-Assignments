using Assignment3;
using Microsoft.Extensions.Logging;

using ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddSimpleConsole(opt =>
    {
        opt.SingleLine = true;
        opt.TimestampFormat = "HH:mm:ss ";
    });
    builder.SetMinimumLevel(LogLevel.Debug);
});

var service = new PaymentService(loggerFactory.CreateLogger<PaymentService>());
var entryLogger = loggerFactory.CreateLogger("GlobalEntry");

Console.WriteLine("=== ASSIGNMENT 3: PAYMENT VALIDATION SERVICE ===\n");

// Success and failure test data
PaymentRequest[] testCases =
{
    new("TXN-101", 12000m, "INR", "UPI", "Standard", false),        // success
    new("TXN-102", 250000m, "USD", "Card", "Premium", true),        // success
    new("", 500m, "INR", "Card", "Standard", false),                // validation: empty id
    new("TXN-103", -100m, "INR", "UPI", "Standard", false),         // validation: negative amount
    new("TXN-104", 5000m, "INR", "UPI", "Standard", true),          // validation: international UPI
    new("TXN-105", 5000m, "EUR", "Card", "Standard", false),        // validation: bad currency
    new("TXN-106", 75000m, "INR", "Card", "Standard", false),       // limit: standard > 50k
    new("TXN-107", 120000m, "INR", "UPI", "Premium", false),        // limit: UPI > 1L
    new("TXN-TIMEOUT", 1500m, "INR", "Card", "Standard", false)     // retryable gateway timeout
};

foreach (var req in testCases)
{
    var res = service.ProcessPayment(req);
    Console.WriteLine($"Result => Tx={req.TransactionId,-11} | Success={res.Success,-5} | Code={res.Code,-11} | Msg={res.Message}");
}

Console.WriteLine("\n=== GLOBAL EXCEPTION HANDLER TEST ===");
string friendlyCode = GlobalExceptionHandler.RunSafely(() =>
{
    // Unhandled crash (InvalidOperationException) caught at entry point
    service.ProcessPayment(new("TXN-CRASH", 1000m, "INR", "Card", "Standard", false));
}, entryLogger);

Console.WriteLine($"Global handler returned friendly error code: {friendlyCode}");
