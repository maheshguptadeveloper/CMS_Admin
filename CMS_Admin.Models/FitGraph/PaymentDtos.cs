using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models.FitGraph;

public class PaymentGatewayConfigDto
{
    public int ConfigId { get; set; }
    public string GatewayName { get; set; } = "FitGraph DummyPay";
    public bool IsDummyEnabled { get; set; }
    public string AllowedEnvironments { get; set; } = "Development,Testing";
    public List<string> EnabledMethods { get; set; } = new();
    public decimal TaxRatePercent { get; set; }
    public decimal FreeShippingThreshold { get; set; }
    public decimal FlatShippingFee { get; set; }
    public bool AllowSimulationInDev { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}

public class UpdatePaymentGatewayConfigRequest
{
    [Required, MaxLength(100)]
    public string GatewayName { get; set; } = "FitGraph DummyPay";
    public bool IsDummyEnabled { get; set; } = true;
    [Required, MaxLength(200)]
    public string AllowedEnvironments { get; set; } = "Development,Testing";
    public List<string> EnabledMethods { get; set; } = new() { "Credit Card", "Debit Card", "UPI", "Net Banking", "Wallet" };
    [Range(0, 50)]
    public decimal TaxRatePercent { get; set; } = 18m;
    [Range(0, 1000000)]
    public decimal FreeShippingThreshold { get; set; } = 999m;
    [Range(0, 10000)]
    public decimal FlatShippingFee { get; set; } = 99m;
    public bool AllowSimulationInDev { get; set; } = true;
}

public class CreatePaymentOrderItemRequest
{
    [Required]
    public long ProductId { get; set; }
    [Range(1, 100)]
    public int Quantity { get; set; }
}

public class CreatePaymentRequest
{
    public long? ExistingOrderId { get; set; }
    public List<CreatePaymentOrderItemRequest> Items { get; set; } = new();
    public string? ShippingAddressJson { get; set; }
    public long? AddressId { get; set; }
    public long? StoreId { get; set; }
    [MaxLength(30)]
    public string DeliveryType { get; set; } = "Standard";
    public decimal? ClientDeliveryCharges { get; set; }
    [Required, MaxLength(40)]
    public string PaymentMethod { get; set; } = "UPI";
    [MaxLength(80)]
    public string? MaskedInstrument { get; set; }
    [MaxLength(100)]
    public string? IdempotencyKey { get; set; }
}

public class OrderItemDto
{
    public long OrderItemId { get; set; }
    public long OrderId { get; set; }
    public long ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public class OrderSummaryDto
{
    public long OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ShippingAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string CurrencyCode { get; set; } = "INR";
    public string OrderStatus { get; set; } = "Created";
    public string PaymentStatus { get; set; } = "Pending";
    public DateTime CreatedAtUtc { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

public class CreatePaymentResponseDto
{
    public OrderSummaryDto Order { get; set; } = new();
    public long TransactionId { get; set; }
    public string TransactionRef { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "INR";
    public string Status { get; set; } = "Created";
    public bool AlreadyPaid { get; set; }
    public bool AllowSimulation { get; set; }
}

public class ProcessPaymentRequest
{
    [Required]
    public long TransactionId { get; set; }
    [MaxLength(30)]
    public string? SimulatedOutcome { get; set; }
    [MaxLength(400)]
    public string? FailureReason { get; set; }
}

public class PaymentRefundDto
{
    public long RefundId { get; set; }
    public string RefundRef { get; set; } = string.Empty;
    public long TransactionId { get; set; }
    public string? TransactionRef { get; set; }
    public long OrderId { get; set; }
    public string? OrderNumber { get; set; }
    public long CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public decimal Amount { get; set; }
    public string RefundType { get; set; } = "Full";
    public string Status { get; set; } = "Pending";
    public string? Reason { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class PaymentDetailsDto
{
    public long TransactionId { get; set; }
    public string TransactionRef { get; set; } = string.Empty;
    public long OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string? IdempotencyKey { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? MaskedInstrument { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "INR";
    public string Status { get; set; } = string.Empty;
    public string? FailureReason { get; set; }
    public string? GatewayResponseJson { get; set; }
    public bool IsSimulated { get; set; }
    public string? SimulatedOutcome { get; set; }
    public DateTime? CapturedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ShippingAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public string OrderPaymentStatus { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
    public List<PaymentRefundDto> Refunds { get; set; } = new();
}

public class PaymentHistoryItemDto
{
    public long TransactionId { get; set; }
    public string TransactionRef { get; set; } = string.Empty;
    public long OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string? MaskedInstrument { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "INR";
    public string Status { get; set; } = string.Empty;
    public string? FailureReason { get; set; }
    public bool IsSimulated { get; set; }
    public string? SimulatedOutcome { get; set; }
    public DateTime? CapturedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public decimal RefundedAmount { get; set; }
}

public class CreateRefundRequest
{
    [Required]
    public long TransactionId { get; set; }
    [Range(0.01, 10000000)]
    public decimal Amount { get; set; }
    [MaxLength(400)]
    public string? Reason { get; set; }
    [MaxLength(30)]
    public string? SimulatedStatus { get; set; }
}

public class UpdateRefundStatusRequest
{
    [Required, MaxLength(30)]
    public string Status { get; set; } = "Success";
}

public class SimulateWebhookRequest
{
    [Required, MaxLength(100)]
    public string EventId { get; set; } = string.Empty;
    [Required, MaxLength(60)]
    public string EventType { get; set; } = string.Empty;
    [MaxLength(60)]
    public string? TransactionRef { get; set; }
    [MaxLength(60)]
    public string? RefundRef { get; set; }
    public string? PayloadJson { get; set; }
}

public class WebhookSimulationResultDto
{
    public bool IsDuplicate { get; set; }
    public bool Applied { get; set; }
    public string Message { get; set; } = string.Empty;
    public long? WebhookLogId { get; set; }
}

public class WebhookLogDto
{
    public long WebhookLogId { get; set; }
    public string EventId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string? TransactionRef { get; set; }
    public string? RefundRef { get; set; }
    public string? PayloadJson { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ProcessingMessage { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class PaymentMethodBreakdownDto
{
    public string PaymentMethod { get; set; } = string.Empty;
    public int TxnCount { get; set; }
    public decimal CapturedVolume { get; set; }
}

public class PaymentDashboardDto
{
    public int TotalTransactions { get; set; }
    public int SuccessfulCount { get; set; }
    public int FailedCount { get; set; }
    public int PendingCount { get; set; }
    public int CancelledCount { get; set; }
    public decimal GrossCapturedAmount { get; set; }
    public decimal TotalRefundedAmount { get; set; }
    public List<PaymentMethodBreakdownDto> MethodBreakdown { get; set; } = new();
    public List<PaymentRefundDto> RecentRefunds { get; set; } = new();
}
