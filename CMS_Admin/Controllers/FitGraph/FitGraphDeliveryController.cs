using System.Security.Claims;
using CMS_Admin.BAL.Services.FitGraph;
using CMS_Admin.Models;
using CMS_Admin.Models.FitGraph;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS_Admin.Controllers.FitGraph;

[ApiController]
[Route("api/fitgraph/delivery")]
public class FitGraphDeliveryController : ControllerBase
{
    private readonly IExpressDeliveryService _expressService;
    private readonly IDeliveryTrackingService _trackingService;
    private readonly IDemoTrackingSimulatorService _demoService;

    public FitGraphDeliveryController(
        IExpressDeliveryService expressService,
        IDeliveryTrackingService trackingService,
        IDemoTrackingSimulatorService demoService)
    {
        _expressService = expressService;
        _trackingService = trackingService;
        _demoService = demoService;
    }

    private long? GetCustomerId()
    {
        var userType = User.FindFirst("UserType")?.Value;
        if (!string.Equals(userType, "Customer", StringComparison.OrdinalIgnoreCase))
            return null;
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return long.TryParse(idStr, out var cid) ? cid : null;
    }

    private bool IsCmsAdmin()
    {
        var userType = User.FindFirst("UserType")?.Value;
        return User.Identity?.IsAuthenticated == true
            && !string.Equals(userType, "Customer", StringComparison.OrdinalIgnoreCase);
    }

    // --- Express Delivery & Checkout Options (Customer) ---
    [HttpPost("options")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<ApiResponse<DeliveryOptionsResponse>>> GetAvailableDeliveryOptions(
        [FromBody] ExpressEligibilityRequest request,
        CancellationToken ct)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized();
        try
        {
            var res = await _expressService.GetAvailableDeliveryOptionsAsync(cid.Value, request, ct);
            return Ok(new ApiResponse<DeliveryOptionsResponse> { Success = true, Data = res });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<DeliveryOptionsResponse> { Success = false, Message = ex.Message });
        }
    }

    [HttpGet("nearest-store")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<ApiResponse<StoreDto>>> GetNearestEligibleStore(
        [FromQuery] decimal latitude,
        [FromQuery] decimal longitude,
        CancellationToken ct)
    {
        var store = await _expressService.GetNearestEligibleStoreAsync(latitude, longitude, ct);
        return Ok(new ApiResponse<StoreDto> { Success = true, Data = store });
    }

    // --- Customer Order Tracking ---
    [HttpGet("orders/{orderId:long}/tracking")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<OrderTrackingDetailsDto>>> GetOrderTrackingDetails(long orderId, CancellationToken ct)
    {
        var customerId = IsCmsAdmin() ? null : GetCustomerId();
        if (!IsCmsAdmin() && !customerId.HasValue) return Unauthorized();

        var details = await _trackingService.GetOrderTrackingDetailsAsync(orderId, customerId, ct);
        if (details is null)
            return NotFound(new ApiResponse<OrderTrackingDetailsDto> { Success = false, Message = "Order not found." });

        return Ok(new ApiResponse<OrderTrackingDetailsDto> { Success = true, Data = details });
    }

    [HttpGet("orders/{orderId:long}/history")]
    [Authorize]
    public ActionResult<ApiResponse<List<DeliveryStatusHistoryDto>>> GetDeliveryStatusHistory(long orderId)
    {
        return Ok(new ApiResponse<List<DeliveryStatusHistoryDto>>
        {
            Success = true,
            Data = _trackingService.GetStatusHistory(orderId)
        });
    }

    [HttpGet("orders/{orderId:long}/location")]
    [Authorize]
    public ActionResult<ApiResponse<LiveLocationDto>> GetLiveDeliveryLocation(long orderId)
    {
        var customerId = IsCmsAdmin() ? null : GetCustomerId();
        if (!IsCmsAdmin() && !customerId.HasValue) return Unauthorized();
        var loc = _trackingService.GetLiveLocation(orderId, customerId);
        return Ok(new ApiResponse<LiveLocationDto> { Success = true, Data = loc });
    }

    [HttpGet("orders/{orderId:long}/route")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<DeliveryRouteDto>>> GetDeliveryRoute(long orderId, CancellationToken ct)
    {
        var customerId = IsCmsAdmin() ? null : GetCustomerId();
        if (!IsCmsAdmin() && !customerId.HasValue) return Unauthorized();
        var route = await _trackingService.GetOrderRouteAsync(orderId, customerId, ct);
        return Ok(new ApiResponse<DeliveryRouteDto> { Success = true, Data = route });
    }

    // --- Delivery Partner Portal Endpoints ---
    [HttpPost("partner/login")]
    [AllowAnonymous]
    public ActionResult<ApiResponse<DeliveryPartnerDto>> PartnerLogin([FromBody] CreateDeliveryPartnerRequest req)
    {
        var partner = _trackingService.PartnerLoginByMobile(req.MobileNumber);
        if (partner is null)
            return NotFound(new ApiResponse<DeliveryPartnerDto> { Success = false, Message = "Delivery partner mobile number not found." });
        return Ok(new ApiResponse<DeliveryPartnerDto> { Success = true, Data = partner });
    }

    [HttpGet("partner/{partnerId:long}/orders")]
    public ActionResult<ApiResponse<List<PartnerAssignedOrderDto>>> GetAssignedOrders(long partnerId)
    {
        return Ok(new ApiResponse<List<PartnerAssignedOrderDto>>
        {
            Success = true,
            Data = _trackingService.GetAssignedOrders(partnerId)
        });
    }

    [HttpPost("partner/accept")]
    public async Task<ActionResult<ApiResponse<bool>>> AcceptDelivery([FromBody] UpdateDeliveryStatusRequest request)
    {
        request.DeliveryStatus = "Order Accepted";
        var ok = await _trackingService.UpdateStatusAsync(request, $"Partner#{request.PartnerId}");
        return Ok(new ApiResponse<bool> { Success = ok, Data = ok });
    }

    [HttpPost("partner/reject")]
    public async Task<ActionResult<ApiResponse<bool>>> RejectDelivery([FromBody] UpdateDeliveryStatusRequest request)
    {
        if (!request.PartnerId.HasValue) return BadRequest();
        var ok = await _trackingService.RejectAssignedOrderAsync(request.OrderId, request.PartnerId.Value, request.Remarks ?? "Unavailable");
        return Ok(new ApiResponse<bool> { Success = ok, Data = ok });
    }

    [HttpPost("partner/start")]
    public async Task<ActionResult<ApiResponse<bool>>> StartDelivery([FromBody] UpdateDeliveryStatusRequest request)
    {
        request.DeliveryStatus = "Out for Delivery";
        var ok = await _trackingService.UpdateStatusAsync(request, $"Partner#{request.PartnerId}");
        return Ok(new ApiResponse<bool> { Success = ok, Data = ok });
    }

    [HttpPost("partner/complete")]
    public async Task<ActionResult<ApiResponse<bool>>> CompleteDelivery([FromBody] UpdateDeliveryStatusRequest request)
    {
        request.DeliveryStatus = "Delivered";
        var ok = await _trackingService.UpdateStatusAsync(request, $"Partner#{request.PartnerId}");
        return Ok(new ApiResponse<bool> { Success = ok, Data = ok });
    }

    [HttpPost("partner/status")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateDeliveryStatus([FromBody] UpdateDeliveryStatusRequest request)
    {
        var updatedBy = IsCmsAdmin() ? "Admin" : $"Partner#{request.PartnerId}";
        var ok = await _trackingService.UpdateStatusAsync(request, updatedBy);
        return Ok(new ApiResponse<bool> { Success = ok, Data = ok });
    }

    [HttpPost("partner/location")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateDeliveryLocation([FromBody] UpdateDeliveryLocationRequest request)
    {
        var ok = await _trackingService.RecordLocationAsync(request, isSimulated: false);
        if (!ok) return BadRequest(new ApiResponse<bool> { Success = false, Message = "Invalid coordinates." });
        return Ok(new ApiResponse<bool> { Success = true, Data = true });
    }

    // --- Admin CMS Configuration & Monitoring ---
    [HttpGet("admin/configurations")]
    [Authorize]
    public ActionResult<ApiResponse<List<DeliveryConfigurationDto>>> GetConfigurations()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<DeliveryConfigurationDto>> { Success = true, Data = _expressService.GetConfigurations() });
    }

    [HttpPut("admin/configurations")]
    [Authorize]
    public ActionResult<ApiResponse<bool>> UpdateConfiguration([FromBody] UpdateDeliveryConfigurationRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _expressService.UpdateConfiguration(request);
        return Ok(new ApiResponse<bool> { Success = ok, Message = ok ? "Configuration saved." : "Update failed.", Data = ok });
    }

    [HttpGet("admin/stores")]
    [Authorize]
    public ActionResult<ApiResponse<List<StoreDto>>> GetStores()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<StoreDto>> { Success = true, Data = _expressService.GetStores() });
    }

    [HttpGet("admin/partners")]
    [Authorize]
    public ActionResult<ApiResponse<List<DeliveryPartnerDto>>> GetPartners()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<DeliveryPartnerDto>> { Success = true, Data = _trackingService.GetPartners(includeSimulated: true) });
    }

    [HttpPost("admin/partners")]
    [Authorize]
    public ActionResult<ApiResponse<DeliveryPartnerDto>> CreatePartner([FromBody] CreateDeliveryPartnerRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var created = _trackingService.CreatePartner(request);
        return Ok(new ApiResponse<DeliveryPartnerDto> { Success = true, Message = "Partner created.", Data = created });
    }

    [HttpGet("admin/orders")]
    [Authorize]
    public ActionResult<ApiResponse<List<AdminDeliveryOrderSummaryDto>>> GetAdminOrders()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminDeliveryOrderSummaryDto>> { Success = true, Data = _trackingService.GetAdminOrders() });
    }

    [HttpPost("admin/assign")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<bool>>> AssignPartner([FromBody] AssignDeliveryPartnerRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = await _trackingService.AssignPartnerAsync(request.OrderId, request.DeliveryPartnerId);
        return Ok(new ApiResponse<bool> { Success = ok, Data = ok });
    }

    // --- Development-Only Demo Tracking Simulator ---
    [HttpGet("admin/demo/allowed")]
    [Authorize]
    public ActionResult<ApiResponse<bool>> IsDemoAllowed()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<bool> { Success = true, Data = _demoService.IsDemoAllowed() });
    }

    [HttpGet("admin/demo/{orderId:long}/state")]
    [Authorize]
    public ActionResult<ApiResponse<DemoSimulationStateDto>> GetDemoState(long orderId)
    {
        if (!IsCmsAdmin()) return Forbid();
        if (!_demoService.IsDemoAllowed()) return StatusCode(403, new ApiResponse<DemoSimulationStateDto> { Success = false, Message = "Demo mode is disabled in Production." });
        return Ok(new ApiResponse<DemoSimulationStateDto> { Success = true, Data = _demoService.GetState(orderId) });
    }

    [HttpPost("admin/demo/{orderId:long}/start")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<DemoSimulationStateDto>>> StartDemo(long orderId, CancellationToken ct)
    {
        if (!IsCmsAdmin()) return Forbid();
        if (!_demoService.IsDemoAllowed()) return StatusCode(403, new ApiResponse<DemoSimulationStateDto> { Success = false, Message = "Demo mode is disabled in Production." });
        try
        {
            var state = await _demoService.StartAsync(orderId, ct);
            return Ok(new ApiResponse<DemoSimulationStateDto> { Success = true, Message = "Demo simulation started.", Data = state });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<DemoSimulationStateDto> { Success = false, Message = ex.Message });
        }
    }

    [HttpPost("admin/demo/{orderId:long}/pause")]
    [Authorize]
    public ActionResult<ApiResponse<DemoSimulationStateDto>> PauseDemo(long orderId)
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<DemoSimulationStateDto> { Success = true, Data = _demoService.Pause(orderId) });
    }

    [HttpPost("admin/demo/{orderId:long}/resume")]
    [Authorize]
    public ActionResult<ApiResponse<DemoSimulationStateDto>> ResumeDemo(long orderId)
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<DemoSimulationStateDto> { Success = true, Data = _demoService.Resume(orderId) });
    }

    [HttpPost("admin/demo/{orderId:long}/stop")]
    [Authorize]
    public ActionResult<ApiResponse<DemoSimulationStateDto>> StopDemo(long orderId)
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<DemoSimulationStateDto> { Success = true, Data = _demoService.Stop(orderId) });
    }
}
