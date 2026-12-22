using System.Security.Claims;
using CMS_Admin.BAL.Services.FitGraph;
using CMS_Admin.Models;
using CMS_Admin.Models.FitGraph;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS_Admin.Controllers.FitGraph;

[ApiController]
[Route("api/fitgraph/my-products")]
[Authorize(Roles = "Customer")]
public class FitGraphMyProductsController : ControllerBase
{
    private readonly IMyProductsService _service;
    private readonly IWebHostEnvironment _env;

    public FitGraphMyProductsController(IMyProductsService service, IWebHostEnvironment env)
    {
        _service = service;
        _env = env;
    }

    private long? GetCustomerId()
    {
        var userType = User.FindFirst("UserType")?.Value;
        if (!string.Equals(userType, "Customer", StringComparison.OrdinalIgnoreCase))
            return null;

        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return long.TryParse(idStr, out var cid) ? cid : null;
    }

    [HttpGet]
    public ActionResult<ApiResponse<MyProductsDashboardDto>> GetDashboard()
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<MyProductsDashboardDto> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var data = _service.GetDashboard(cid.Value);
        return Ok(new ApiResponse<MyProductsDashboardDto> { Success = true, Data = data });
    }

    [HttpGet("{id:long}")]
    public ActionResult<ApiResponse<MyOwnedProductDetailDto>> GetProductDetail(long id)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<MyOwnedProductDetailDto> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var detail = _service.GetProductDetail(id, cid.Value);
        if (detail == null) return NotFound(new ApiResponse<MyOwnedProductDetailDto> { Success = false, Message = "Owned product not found.", StatusCode = 404 });

        return Ok(new ApiResponse<MyOwnedProductDetailDto> { Success = true, Data = detail });
    }

    [HttpPost]
    public ActionResult<ApiResponse<object>> RegisterProduct([FromBody] RegisterMyProductRequest request)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<object> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        if (!request.ProductId.HasValue && string.IsNullOrWhiteSpace(request.CustomProductName))
        {
            return BadRequest(new ApiResponse<object> { Success = false, Message = "Either ProductId or CustomProductName is required.", StatusCode = 400 });
        }

        var id = _service.RegisterOwnedProduct(cid.Value, request);
        return Ok(new ApiResponse<object> { Success = true, Message = "Product registered to My Products.", Data = new { customerOwnedProductId = id } });
    }

    [HttpPut("{id:long}")]
    public ActionResult<ApiResponse<object>> UpdateProduct(long id, [FromBody] UpdateMyProductRequest request)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<object> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var updated = _service.UpdateOwnedProduct(id, cid.Value, request);
        if (!updated) return NotFound(new ApiResponse<object> { Success = false, Message = "Owned product not found.", StatusCode = 404 });

        return Ok(new ApiResponse<object> { Success = true, Message = "Product ownership details updated." });
    }

    [HttpDelete("{id:long}")]
    public ActionResult<ApiResponse<object>> DeleteProduct(long id)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<object> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var deleted = _service.DeleteOwnedProduct(id, cid.Value);
        if (!deleted) return NotFound(new ApiResponse<object> { Success = false, Message = "Owned product not found.", StatusCode = 404 });

        return Ok(new ApiResponse<object> { Success = true, Message = "Product removed from My Products." });
    }

    [HttpGet("{id:long}/maintenance")]
    public ActionResult<ApiResponse<List<MyProductMaintenanceDto>>> GetMaintenance(long id)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<List<MyProductMaintenanceDto>> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        return Ok(new ApiResponse<List<MyProductMaintenanceDto>> { Success = true, Data = _service.GetMaintenance(id, cid.Value) });
    }

    [HttpPost("{id:long}/maintenance")]
    public ActionResult<ApiResponse<object>> AddMaintenance(long id, [FromBody] AddMaintenanceRequest request)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<object> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var maintId = _service.AddMaintenance(id, cid.Value, request);
        if (maintId <= 0) return NotFound(new ApiResponse<object> { Success = false, Message = "Owned product not found.", StatusCode = 404 });

        return Ok(new ApiResponse<object> { Success = true, Message = "Maintenance reminder added.", Data = new { maintenanceId = maintId } });
    }

    [HttpPatch("maintenance/{maintenanceId:long}/status")]
    public ActionResult<ApiResponse<object>> UpdateMaintenanceStatus(long maintenanceId, [FromBody] UpdateMaintenanceStatusRequest request)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<object> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var ok = _service.UpdateMaintenanceStatus(maintenanceId, cid.Value, request.Status);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Maintenance item not found.", StatusCode = 404 });

        return Ok(new ApiResponse<object> { Success = true, Message = "Maintenance status updated." });
    }

    [HttpGet("{id:long}/service-history")]
    public ActionResult<ApiResponse<List<MyProductServiceRecordDto>>> GetServiceHistory(long id)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<List<MyProductServiceRecordDto>> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        return Ok(new ApiResponse<List<MyProductServiceRecordDto>> { Success = true, Data = _service.GetServiceHistory(id, cid.Value) });
    }

    [HttpPost("{id:long}/service-history")]
    public ActionResult<ApiResponse<object>> AddServiceRecord(long id, [FromBody] AddServiceRecordRequest request)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<object> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var svcId = _service.AddServiceRecord(id, cid.Value, request);
        if (svcId <= 0) return NotFound(new ApiResponse<object> { Success = false, Message = "Owned product not found.", StatusCode = 404 });

        return Ok(new ApiResponse<object> { Success = true, Message = "Service record logged.", Data = new { serviceHistoryId = svcId } });
    }

    [HttpGet("{id:long}/documents")]
    public ActionResult<ApiResponse<List<MyProductDocumentDto>>> GetDocuments(long id)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<List<MyProductDocumentDto>> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        return Ok(new ApiResponse<List<MyProductDocumentDto>> { Success = true, Data = _service.GetDocuments(id, cid.Value) });
    }

    [HttpPost("{id:long}/documents")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<ApiResponse<MyProductDocumentDto>>> UploadDocument(long id, [FromForm] string documentType, IFormFile file)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<MyProductDocumentDto> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        try
        {
            var doc = await _service.UploadDocumentAsync(id, cid.Value, documentType, file, _env.ContentRootPath);
            if (doc == null) return NotFound(new ApiResponse<MyProductDocumentDto> { Success = false, Message = "Owned product not found.", StatusCode = 404 });

            return Ok(new ApiResponse<MyProductDocumentDto> { Success = true, Message = "Document uploaded to private vault.", Data = doc });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<MyProductDocumentDto> { Success = false, Message = ex.Message, StatusCode = 400 });
        }
    }

    [HttpGet("documents/{documentId:long}/download")]
    public async Task<IActionResult> DownloadDocument(long documentId)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized();

        var doc = await _service.DownloadDocumentAsync(documentId, cid.Value, _env.ContentRootPath);
        if (doc == null) return NotFound();

        return File(doc.FileBytes, doc.ContentType, doc.OriginalFileName);
    }

    [HttpDelete("documents/{documentId:long}")]
    public ActionResult<ApiResponse<object>> DeleteDocument(long documentId)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<object> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var deleted = _service.DeleteDocument(documentId, cid.Value, _env.ContentRootPath);
        if (!deleted) return NotFound(new ApiResponse<object> { Success = false, Message = "Document not found.", StatusCode = 404 });

        return Ok(new ApiResponse<object> { Success = true, Message = "Document deleted." });
    }

    [HttpGet("activity")]
    public ActionResult<ApiResponse<List<MyProductActivityDto>>> GetActivity([FromQuery] long? ownedProductId = null)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<List<MyProductActivityDto>> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        return Ok(new ApiResponse<List<MyProductActivityDto>> { Success = true, Data = _service.GetActivity(cid.Value, ownedProductId) });
    }

    [HttpPost("ai/ask")]
    public async Task<ActionResult<ApiResponse<AskMyProductsResponseDto>>> AskAi([FromBody] AskMyProductsRequest request, CancellationToken ct)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<AskMyProductsResponseDto> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        var answer = await _service.AskAboutMyProductsAsync(cid.Value, request, ct);
        return Ok(new ApiResponse<AskMyProductsResponseDto> { Success = true, Data = answer });
    }

    [HttpGet("upgrades")]
    public ActionResult<ApiResponse<List<MyProductUpgradeDto>>> GetUpgrades([FromQuery] long? ownedProductId = null)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized(new ApiResponse<List<MyProductUpgradeDto>> { Success = false, Message = "Customer authentication required.", StatusCode = 401 });

        return Ok(new ApiResponse<List<MyProductUpgradeDto>> { Success = true, Data = _service.GetUpgradeRecommendations(cid.Value, ownedProductId) });
    }
}
