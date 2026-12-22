using System.Security.Claims;
using CMS_Admin.BAL.Services.FitGraph;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models;
using CMS_Admin.Models.FitGraph;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS_Admin.Controllers.FitGraph;

[ApiController]
[Route("api/payment")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly IDeliveryDal _deliveryDal;
    private readonly IDeliveryTrackingService _trackingService;

    public PaymentController(
        IPaymentService paymentService,
        IDeliveryDal deliveryDal,
        IDeliveryTrackingService trackingService)
    {
        _paymentService = paymentService;
        _deliveryDal = deliveryDal;
        _trackingService = trackingService;
    }

    private long? GetCustomerId()
    {
        var userType = User.FindFirst("UserType")?.Value;
        if (!string.Equals(userType, "Customer", StringComparison.OrdinalIgnoreCase))
            return null;

        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return long.TryParse(idStr, out var cid) ? cid : null;
    }

    private bool IsCmsAdminUser()
    {
        var userType = User.FindFirst("UserType")?.Value;
        return User.Identity?.IsAuthenticated == true
            && !string.Equals(userType, "Customer", StringComparison.OrdinalIgnoreCase);
    }

    [HttpGet("config")]
    [Authorize(Roles = "Customer")]
    public ActionResult<ApiResponse<PaymentGatewayConfigDto>> GetPublicConfig()
    {
        return Ok(new ApiResponse<PaymentGatewayConfigDto>
        {
            Success = true,
            Data = _paymentService.GetPublicConfig()
        });
    }

    [HttpPost("create")]
    [Authorize(Roles = "Customer")]
    public ActionResult<ApiResponse<CreatePaymentResponseDto>> Create([FromBody] CreatePaymentRequest request)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue)
            return Unauthorized(new ApiResponse<CreatePaymentResponseDto> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        try
        {
            var result = _paymentService.CreatePayment(cid.Value, request);
            if (request.AddressId.HasValue || !string.Equals(request.DeliveryType, "Standard", StringComparison.OrdinalIgnoreCase))
            {
                var isExpress = string.Equals(request.DeliveryType, "Express", StringComparison.OrdinalIgnoreCase);
                var estMin = isExpress ? 10 : 1440;
                _deliveryDal.AttachDeliveryToOrder(
                    result.Order.OrderId,
                    request.AddressId,
                    request.StoreId,
                    isExpress ? "Express" : "Standard",
                    request.ClientDeliveryCharges ?? 0m,
                    estMin);
            }
            return Ok(new ApiResponse<CreatePaymentResponseDto> { Success = true, Message = "Payment session created.", Data = result });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new ApiResponse<CreatePaymentResponseDto> { Success = false, Message = ex.Message, StatusCode = 403 });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ApiResponse<CreatePaymentResponseDto> { Success = false, Message = ex.Message, StatusCode = 404 });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<CreatePaymentResponseDto> { Success = false, Message = ex.Message, StatusCode = 400 });
        }
    }

    [HttpPost("process")]
    [Authorize(Roles = "Customer")]
    public ActionResult<ApiResponse<PaymentDetailsDto>> Process([FromBody] ProcessPaymentRequest request)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue)
            return Unauthorized(new ApiResponse<PaymentDetailsDto> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        try
        {
            var result = _paymentService.ProcessPayment(cid.Value, request);
            if (string.Equals(result.Status, "Success", StringComparison.OrdinalIgnoreCase))
            {
                _ = _trackingService.UpdateStatusAsync(new UpdateDeliveryStatusRequest
                {
                    OrderId = result.OrderId,
                    DeliveryStatus = "Payment Confirmed",
                    Remarks = $"Payment confirmed via {result.PaymentMethod}"
                }, "PaymentGateway");
            }
            return Ok(new ApiResponse<PaymentDetailsDto> { Success = true, Message = $"Payment {result.Status}.", Data = result });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new ApiResponse<PaymentDetailsDto> { Success = false, Message = ex.Message, StatusCode = 403 });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ApiResponse<PaymentDetailsDto> { Success = false, Message = ex.Message, StatusCode = 404 });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<PaymentDetailsDto> { Success = false, Message = ex.Message, StatusCode = 400 });
        }
    }

    [HttpGet("status/{orderId:long}")]
    [Authorize(Roles = "Customer")]
    public ActionResult<ApiResponse<PaymentDetailsDto>> GetStatusByOrder(long orderId)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue)
            return Unauthorized(new ApiResponse<PaymentDetailsDto> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var details = _paymentService.GetStatusByOrder(orderId, cid.Value);
        if (details == null)
            return NotFound(new ApiResponse<PaymentDetailsDto> { Success = false, Message = "Payment status not found for this order.", StatusCode = 404 });

        return Ok(new ApiResponse<PaymentDetailsDto> { Success = true, Data = details });
    }

    [HttpGet("details/{transactionId:long}")]
    [Authorize(Roles = "Customer")]
    public ActionResult<ApiResponse<PaymentDetailsDto>> GetDetails(long transactionId)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue)
            return Unauthorized(new ApiResponse<PaymentDetailsDto> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var details = _paymentService.GetDetailsByTransaction(transactionId, cid.Value);
        if (details == null)
            return NotFound(new ApiResponse<PaymentDetailsDto> { Success = false, Message = "Transaction not found.", StatusCode = 404 });

        return Ok(new ApiResponse<PaymentDetailsDto> { Success = true, Data = details });
    }

    [HttpGet("history")]
    [Authorize(Roles = "Customer")]
    public ActionResult<ApiResponse<List<PaymentHistoryItemDto>>> GetHistory(
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] string? method = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue)
            return Unauthorized(new ApiResponse<List<PaymentHistoryItemDto>> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var list = _paymentService.GetHistory(cid.Value, search, status, method, dateFrom, dateTo);
        return Ok(new ApiResponse<List<PaymentHistoryItemDto>> { Success = true, Data = list });
    }

    [HttpPost("refund")]
    [Authorize(Roles = "Customer")]
    public ActionResult<ApiResponse<PaymentRefundDto>> CreateCustomerRefund([FromBody] CreateRefundRequest request)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue)
            return Unauthorized(new ApiResponse<PaymentRefundDto> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        try
        {
            var (success, message, refund) = _paymentService.CreateRefund(cid.Value, request);
            if (!success)
                return BadRequest(new ApiResponse<PaymentRefundDto> { Success = false, Message = message, StatusCode = 400 });

            return Ok(new ApiResponse<PaymentRefundDto> { Success = true, Message = message, Data = refund });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new ApiResponse<PaymentRefundDto> { Success = false, Message = ex.Message, StatusCode = 403 });
        }
    }

    [HttpGet("refund/{refundId:long}")]
    [Authorize(Roles = "Customer")]
    public ActionResult<ApiResponse<PaymentRefundDto>> GetRefund(long refundId)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue)
            return Unauthorized(new ApiResponse<PaymentRefundDto> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var refund = _paymentService.GetRefundById(refundId, cid.Value);
        if (refund == null)
            return NotFound(new ApiResponse<PaymentRefundDto> { Success = false, Message = "Refund not found.", StatusCode = 404 });

        return Ok(new ApiResponse<PaymentRefundDto> { Success = true, Data = refund });
    }

    // ==================== RESTRICTED WEBHOOK & CMS ADMIN ENDPOINTS ====================

    [HttpPost("webhook/simulate")]
    [Authorize]
    public ActionResult<ApiResponse<WebhookSimulationResultDto>> SimulateWebhook([FromBody] SimulateWebhookRequest request)
    {
        if (!IsCmsAdminUser())
            return Forbid();

        try
        {
            var res = _paymentService.SimulateWebhook(request);
            return Ok(new ApiResponse<WebhookSimulationResultDto> { Success = true, Message = res.Message, Data = res });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new ApiResponse<WebhookSimulationResultDto> { Success = false, Message = ex.Message, StatusCode = 403 });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<WebhookSimulationResultDto> { Success = false, Message = ex.Message, StatusCode = 400 });
        }
    }

    [HttpGet("admin/dashboard")]
    [Authorize]
    public ActionResult<ApiResponse<PaymentDashboardDto>> GetAdminDashboard()
    {
        if (!IsCmsAdminUser()) return Forbid();
        return Ok(new ApiResponse<PaymentDashboardDto> { Success = true, Data = _paymentService.GetDashboardAndReports() });
    }

    [HttpGet("admin/transactions")]
    [Authorize]
    public ActionResult<ApiResponse<List<PaymentHistoryItemDto>>> GetAdminTransactions(
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] string? method = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null)
    {
        if (!IsCmsAdminUser()) return Forbid();
        return Ok(new ApiResponse<List<PaymentHistoryItemDto>>
        {
            Success = true,
            Data = _paymentService.GetHistory(null, search, status, method, dateFrom, dateTo)
        });
    }

    [HttpGet("admin/transactions/{transactionId:long}")]
    [Authorize]
    public ActionResult<ApiResponse<PaymentDetailsDto>> GetAdminTransactionDetail(long transactionId)
    {
        if (!IsCmsAdminUser()) return Forbid();
        var details = _paymentService.GetDetailsByTransaction(transactionId, null);
        if (details == null) return NotFound(new ApiResponse<PaymentDetailsDto> { Success = false, Message = "Transaction not found.", StatusCode = 404 });
        return Ok(new ApiResponse<PaymentDetailsDto> { Success = true, Data = details });
    }

    [HttpPost("admin/refund")]
    [Authorize]
    public ActionResult<ApiResponse<PaymentRefundDto>> CreateAdminRefund([FromBody] CreateRefundRequest request)
    {
        if (!IsCmsAdminUser()) return Forbid();
        var (success, message, refund) = _paymentService.CreateRefund(null, request);
        if (!success) return BadRequest(new ApiResponse<PaymentRefundDto> { Success = false, Message = message, StatusCode = 400 });
        return Ok(new ApiResponse<PaymentRefundDto> { Success = true, Message = message, Data = refund });
    }

    [HttpPatch("admin/refund/{refundId:long}/status")]
    [Authorize]
    public ActionResult<ApiResponse<object>> UpdateAdminRefundStatus(long refundId, [FromBody] UpdateRefundStatusRequest request)
    {
        if (!IsCmsAdminUser()) return Forbid();
        var (updated, msg) = _paymentService.UpdateRefundStatus(refundId, request.Status);
        if (!updated) return BadRequest(new ApiResponse<object> { Success = false, Message = msg, StatusCode = 400 });
        return Ok(new ApiResponse<object> { Success = true, Message = msg });
    }

    [HttpGet("admin/config")]
    [Authorize]
    public ActionResult<ApiResponse<PaymentGatewayConfigDto>> GetAdminConfig()
    {
        if (!IsCmsAdminUser()) return Forbid();
        return Ok(new ApiResponse<PaymentGatewayConfigDto> { Success = true, Data = _paymentService.GetAdminConfig() });
    }

    [HttpPut("admin/config")]
    [Authorize]
    public ActionResult<ApiResponse<PaymentGatewayConfigDto>> UpdateAdminConfig([FromBody] UpdatePaymentGatewayConfigRequest request)
    {
        if (!IsCmsAdminUser()) return Forbid();
        var actor = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue(ClaimTypes.Email) ?? "CMSAdmin";
        return Ok(new ApiResponse<PaymentGatewayConfigDto> { Success = true, Message = "Gateway configuration updated.", Data = _paymentService.UpdateConfig(request, actor) });
    }

    [HttpGet("admin/webhooks")]
    [Authorize]
    public ActionResult<ApiResponse<List<WebhookLogDto>>> GetAdminWebhooks()
    {
        if (!IsCmsAdminUser()) return Forbid();
        return Ok(new ApiResponse<List<WebhookLogDto>> { Success = true, Data = _paymentService.GetWebhookLogs() });
    }
}
