using System.Text.Json;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;
using Microsoft.Extensions.Hosting;

namespace CMS_Admin.BAL.Services.FitGraph;

public class PaymentService : IPaymentService
{
    private static readonly HashSet<string> ValidOutcomes = new(StringComparer.OrdinalIgnoreCase)
    {
        "Success", "Failed", "Pending", "Cancelled"
    };

    private static readonly HashSet<string> ValidRefundStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Pending", "Success", "Failed"
    };

    private static readonly HashSet<string> ValidWebhookEvents = new(StringComparer.OrdinalIgnoreCase)
    {
        "payment.success", "payment.failed", "payment.pending", "payment.cancelled",
        "refund.created", "refund.processed", "refund.failed"
    };

    private readonly IPaymentDal _dal;
    private readonly IHostEnvironment _env;
    private readonly IFileLoggerService _logger;

    public PaymentService(IPaymentDal dal, IHostEnvironment env, IFileLoggerService logger)
    {
        _dal = dal;
        _env = env;
        _logger = logger;
    }

    public PaymentGatewayConfigDto GetPublicConfig()
    {
        var cfg = _dal.GetGatewayConfig();
        cfg.AllowSimulationInDev = cfg.AllowSimulationInDev && IsDummyEnvironmentAllowed(cfg);
        return cfg;
    }

    public PaymentGatewayConfigDto GetAdminConfig() => _dal.GetGatewayConfig();

    public PaymentGatewayConfigDto UpdateConfig(UpdatePaymentGatewayConfigRequest request, string updatedBy)
    {
        var updated = _dal.UpdateGatewayConfig(request, updatedBy);
        _logger.LogInformation($"Payment gateway config updated by {updatedBy}. IsDummyEnabled={updated.IsDummyEnabled}");
        return updated;
    }

    public CreatePaymentResponseDto CreatePayment(long customerId, CreatePaymentRequest request)
    {
        var cfg = EnsureDummyGatewayAllowed();

        if (cfg.EnabledMethods.Count > 0 && !cfg.EnabledMethods.Contains(request.PaymentMethod, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Payment method '{request.PaymentMethod}' is not enabled.");
        }

        OrderSummaryDto order;
        if (request.ExistingOrderId.HasValue && request.ExistingOrderId.Value > 0)
        {
            var existingDetails = _dal.GetPaymentDetails(null, request.ExistingOrderId.Value, customerId);
            if (existingDetails == null)
            {
                throw new KeyNotFoundException("Order not found for this customer.");
            }
            order = new OrderSummaryDto
            {
                OrderId = existingDetails.OrderId,
                OrderNumber = existingDetails.OrderNumber,
                CustomerId = existingDetails.CustomerId,
                SubtotalAmount = existingDetails.SubtotalAmount,
                DiscountAmount = existingDetails.DiscountAmount,
                TaxAmount = existingDetails.TaxAmount,
                ShippingAmount = existingDetails.ShippingAmount,
                TotalAmount = existingDetails.TotalAmount,
                CurrencyCode = existingDetails.CurrencyCode,
                OrderStatus = existingDetails.OrderStatus,
                PaymentStatus = existingDetails.OrderPaymentStatus,
                Items = existingDetails.Items
            };
        }
        else
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                throw new ArgumentException("At least one cart item is required to create an order.");
            }
            var itemsJson = JsonSerializer.Serialize(request.Items.Select(i => new { productId = i.ProductId, quantity = i.Quantity }));
            order = _dal.CreateOrderFromCart(customerId, itemsJson, request.ShippingAddressJson);
        }

        var txnRef = $"TXN-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var safeMasked = SanitizeMaskedInstrument(request.MaskedInstrument);

        var (found, alreadyPaid, txnId) = _dal.CreatePaymentTransaction(
            order.OrderId,
            customerId,
            txnRef,
            string.IsNullOrWhiteSpace(request.IdempotencyKey) ? null : request.IdempotencyKey.Trim(),
            request.PaymentMethod.Trim(),
            safeMasked);

        if (!found || !txnId.HasValue)
        {
            throw new KeyNotFoundException("Unable to locate order for this customer.");
        }

        var details = _dal.GetPaymentDetails(txnId.Value, null, customerId)
            ?? throw new InvalidOperationException("Failed to retrieve created transaction.");

        _logger.LogInformation($"Created dummy payment {details.TransactionRef} for Order {order.OrderNumber} (CustomerId={customerId}, Amount={details.Amount}, AlreadyPaid={alreadyPaid})");

        return new CreatePaymentResponseDto
        {
            Order = order,
            TransactionId = details.TransactionId,
            TransactionRef = details.TransactionRef,
            Amount = details.Amount,
            CurrencyCode = details.CurrencyCode,
            Status = details.Status,
            AlreadyPaid = alreadyPaid,
            AllowSimulation = cfg.AllowSimulationInDev && IsDummyEnvironmentAllowed(cfg)
        };
    }

    public PaymentDetailsDto ProcessPayment(long customerId, ProcessPaymentRequest request)
    {
        var cfg = EnsureDummyGatewayAllowed();

        var existing = _dal.GetPaymentDetails(request.TransactionId, null, customerId)
            ?? throw new KeyNotFoundException("Payment transaction not found.");

        if (string.Equals(existing.Status, "Success", StringComparison.OrdinalIgnoreCase))
        {
            return existing;
        }

        var outcome = "Success";
        if (!string.IsNullOrWhiteSpace(request.SimulatedOutcome))
        {
            if (!cfg.AllowSimulationInDev || !IsDummyEnvironmentAllowed(cfg))
            {
                throw new InvalidOperationException("Payment outcome simulation is disabled.");
            }
            if (!ValidOutcomes.Contains(request.SimulatedOutcome.Trim()))
            {
                throw new ArgumentException("Invalid simulated outcome. Use Success, Failed, Pending, or Cancelled.");
            }
            outcome = NormalizeOutcome(request.SimulatedOutcome.Trim());
        }

        string? failureReason = outcome switch
        {
            "Failed" => string.IsNullOrWhiteSpace(request.FailureReason) ? "Simulated bank/issuer decline." : request.FailureReason.Trim(),
            "Cancelled" => string.IsNullOrWhiteSpace(request.FailureReason) ? "Cancelled by user during checkout." : request.FailureReason.Trim(),
            _ => null
        };

        var gatewayResponse = JsonSerializer.Serialize(new
        {
            gateway = cfg.GatewayName,
            environment = _env.EnvironmentName,
            transactionRef = existing.TransactionRef,
            simulatedOutcome = outcome,
            processedAtUtc = DateTime.UtcNow
        });

        var (updated, msg) = _dal.UpdatePaymentStatus(existing.TransactionId, customerId, outcome, failureReason, gatewayResponse, outcome);
        if (!updated)
        {
            throw new InvalidOperationException(msg);
        }

        _logger.LogInformation($"Processed dummy payment {existing.TransactionRef} -> {outcome} (CustomerId={customerId})");
        return _dal.GetPaymentDetails(existing.TransactionId, null, customerId)!;
    }

    public PaymentDetailsDto? GetStatusByOrder(long orderId, long? customerId)
        => _dal.GetPaymentDetails(null, orderId, customerId);

    public PaymentDetailsDto? GetDetailsByTransaction(long transactionId, long? customerId)
        => _dal.GetPaymentDetails(transactionId, null, customerId);

    public List<PaymentHistoryItemDto> GetHistory(long? customerId, string? search, string? status, string? paymentMethod, DateTime? dateFrom, DateTime? dateTo)
        => _dal.GetPaymentHistory(customerId, search, status, paymentMethod, dateFrom, dateTo);

    public (bool Success, string Message, PaymentRefundDto? Refund) CreateRefund(long? customerId, CreateRefundRequest request)
    {
        var cfg = EnsureDummyGatewayAllowed();

        var targetStatus = customerId.HasValue ? "Pending" : "Success";
        if (!string.IsNullOrWhiteSpace(request.SimulatedStatus))
        {
            if (!cfg.AllowSimulationInDev || !IsDummyEnvironmentAllowed(cfg))
            {
                return (false, "Refund outcome simulation is disabled.", null);
            }
            if (!ValidRefundStatuses.Contains(request.SimulatedStatus.Trim()))
            {
                return (false, "Invalid refund status. Use Pending, Success, or Failed.", null);
            }
            targetStatus = char.ToUpperInvariant(request.SimulatedStatus.Trim()[0]) + request.SimulatedStatus.Trim()[1..].ToLowerInvariant();
        }

        var refundRef = $"REF-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var (success, message, refundId) = _dal.CreatePaymentRefund(
            request.TransactionId,
            customerId,
            refundRef,
            request.Amount,
            request.Reason,
            targetStatus);

        if (!success)
        {
            return (false, message, null);
        }

        _logger.LogInformation($"Created dummy refund {refundRef} for TransactionId={request.TransactionId}, Amount={request.Amount}, Status={targetStatus}");
        var refund = _dal.GetRefundById(refundId, customerId);
        return (true, message, refund);
    }

    public (bool Updated, string Message) UpdateRefundStatus(long refundId, string status)
    {
        EnsureDummyGatewayAllowed();
        if (!ValidRefundStatuses.Contains(status.Trim()))
        {
            return (false, "Invalid refund status.");
        }
        return _dal.UpdateRefundStatus(refundId, status.Trim());
    }

    public PaymentRefundDto? GetRefundById(long refundId, long? customerId)
        => _dal.GetRefundById(refundId, customerId);

    public WebhookSimulationResultDto SimulateWebhook(SimulateWebhookRequest request)
    {
        EnsureDummyGatewayAllowed();

        if (!ValidWebhookEvents.Contains(request.EventType.Trim()))
        {
            throw new ArgumentException("Unsupported webhook event type.");
        }

        var res = _dal.InsertPaymentWebhookLog(request);
        _logger.LogInformation($"Simulated webhook {request.EventType} (EventId={request.EventId}): Duplicate={res.IsDuplicate}, Applied={res.Applied}, Msg={res.Message}");
        return res;
    }

    public PaymentDashboardDto GetDashboardAndReports() => _dal.GetPaymentDashboardAndReports();

    public List<WebhookLogDto> GetWebhookLogs() => _dal.GetWebhookLogs();

    private PaymentGatewayConfigDto EnsureDummyGatewayAllowed()
    {
        var cfg = _dal.GetGatewayConfig();
        if (!IsDummyEnvironmentAllowed(cfg))
        {
            throw new UnauthorizedAccessException("Dummy payment gateway is blocked in Production or disabled in gateway configuration.");
        }
        return cfg;
    }

    private bool IsDummyEnvironmentAllowed(PaymentGatewayConfigDto cfg)
    {
        if (!cfg.IsDummyEnabled) return false;
        if (_env.IsProduction()) return false;

        var allowed = (cfg.AllowedEnvironments ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return allowed.Length == 0 || allowed.Contains(_env.EnvironmentName, StringComparer.OrdinalIgnoreCase);
    }

    private static string NormalizeOutcome(string outcome) => outcome.ToLowerInvariant() switch
    {
        "success" => "Success",
        "failed" => "Failed",
        "pending" => "Pending",
        "cancelled" => "Cancelled",
        _ => "Success"
    };

    private static string? SanitizeMaskedInstrument(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        var trimmed = input.Trim();
        return trimmed.Length > 40 ? trimmed[..40] : trimmed;
    }
}
