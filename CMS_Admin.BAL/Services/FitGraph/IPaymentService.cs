using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph;

public interface IPaymentService
{
    PaymentGatewayConfigDto GetPublicConfig();
    PaymentGatewayConfigDto GetAdminConfig();
    PaymentGatewayConfigDto UpdateConfig(UpdatePaymentGatewayConfigRequest request, string updatedBy);

    CreatePaymentResponseDto CreatePayment(long customerId, CreatePaymentRequest request);
    PaymentDetailsDto ProcessPayment(long customerId, ProcessPaymentRequest request);
    PaymentDetailsDto? GetStatusByOrder(long orderId, long? customerId);
    PaymentDetailsDto? GetDetailsByTransaction(long transactionId, long? customerId);
    List<PaymentHistoryItemDto> GetHistory(long? customerId, string? search, string? status, string? paymentMethod, DateTime? dateFrom, DateTime? dateTo);

    (bool Success, string Message, PaymentRefundDto? Refund) CreateRefund(long? customerId, CreateRefundRequest request);
    (bool Updated, string Message) UpdateRefundStatus(long refundId, string status);
    PaymentRefundDto? GetRefundById(long refundId, long? customerId);

    WebhookSimulationResultDto SimulateWebhook(SimulateWebhookRequest request);
    PaymentDashboardDto GetDashboardAndReports();
    List<WebhookLogDto> GetWebhookLogs();
}
