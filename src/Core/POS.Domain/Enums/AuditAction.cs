namespace POS.Domain.Enums;

public enum AuditAction { Created, Updated, Deleted }

public enum UserActionType
{
    Login,
    Logout,
    LoginFailed,
    PasswordChanged,
    PermissionGranted,
    PermissionRevoked,
    OrderVoided,
    OrderRefunded,
    DiscountApplied,
    StockAdjusted,
    PriceChanged,
    InvoiceReported,
    PaymentApproved,
    ShiftOpened,
    ShiftClosed,
    DataExported,
    SettingsChanged,
    UserCreated,
    UserDisabled,
    Other
}
