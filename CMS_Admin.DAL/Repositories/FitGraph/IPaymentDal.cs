using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph;

public interface IPaymentDal
{
    PaymentGatewayConfigDto GetGatewayConfig();
    PaymentGatewayConfigDto UpdateGatewayConfig(UpdatePaymentGatewayConfigRequest request, string updatedBy);

    OrderSummaryDto CreateOrderFromCart(long customerId, string itemsJson, string? shippingAddressJson);
    (bool Found, bool AlreadyPaid, long? TransactionId) CreatePaymentTransaction(long orderId, long customerId, string transactionRef, string? idempotencyKey, string paymentMethod, string? maskedInstrument);
    (bool Updated, string Message) UpdatePaymentStatus(long transactionId, long? customerId, string newStatus, string? failureReason, string? gatewayResponseJson, string? simulatedOutcome);

    PaymentDetailsDto? GetPaymentDetails(long? transactionId, long? orderId, long? customerId);
    List<PaymentHistoryItemDto> GetPaymentHistory(long? customerId, string? search, string? status, string? paymentMethod, DateTime? dateFrom, DateTime? dateTo);

    (bool Success, string Message, long RefundId) CreatePaymentRefund(long transactionId, long? customerId, string refundRef, decimal amount, string? reason, string targetStatus);
    (bool Updated, string Message) UpdateRefundStatus(long refundId, string status);
    PaymentRefundDto? GetRefundById(long refundId, long? customerId);

    WebhookSimulationResultDto InsertPaymentWebhookLog(SimulateWebhookRequest request);
    PaymentDashboardDto GetPaymentDashboardAndReports();
    List<WebhookLogDto> GetWebhookLogs();
}
