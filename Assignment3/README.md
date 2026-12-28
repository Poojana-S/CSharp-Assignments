# Assignment 3 – Payment Validation Service

## Notes

### 1. Why `sealed` Class and `sealed override`?
- `FinalReceipt` is marked `sealed` so no subclass can inherit and mutate or spoof receipt data after payment authorization.
- `StandardGateway.Authorize` is a `sealed override` so subclasses cannot accidentally bypass the core authorization/security check in `GatewayBase`.

### 2. Catch Ordering & Filter
- Catch blocks are ordered from most specific (`ValidationException`, `LimitExceededException`) to base (`PaymentException`), with `when (ex.IsRetryable)` catching transient gateway timeouts before non-retryable `PaymentException`s.
- `finally` guarantees the gateway connection flag/resource is always released.
