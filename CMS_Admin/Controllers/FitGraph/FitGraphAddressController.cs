using System.Security.Claims;
using CMS_Admin.BAL.Services.FitGraph;
using CMS_Admin.Models;
using CMS_Admin.Models.FitGraph;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS_Admin.Controllers.FitGraph;

[ApiController]
[Route("api/fitgraph/addresses")]
[Authorize(Roles = "Customer")]
public class FitGraphAddressController : ControllerBase
{
    private readonly IAddressService _addressService;

    public FitGraphAddressController(IAddressService addressService)
    {
        _addressService = addressService;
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
    public ActionResult<ApiResponse<List<CustomerAddressDto>>> GetCustomerAddresses()
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized();
        return Ok(new ApiResponse<List<CustomerAddressDto>>
        {
            Success = true,
            Data = _addressService.GetCustomerAddresses(cid.Value)
        });
    }

    [HttpGet("{addressId:long}")]
    public ActionResult<ApiResponse<CustomerAddressDto>> GetAddressById(long addressId)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized();
        var addr = _addressService.GetAddressById(addressId, cid.Value);
        if (addr is null) return NotFound(new ApiResponse<CustomerAddressDto> { Success = false, Message = "Address not found." });
        return Ok(new ApiResponse<CustomerAddressDto> { Success = true, Data = addr });
    }

    [HttpPost]
    public ActionResult<ApiResponse<CustomerAddressDto>> SaveCustomerAddress([FromBody] SaveCustomerAddressRequest request)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized();
        try
        {
            var saved = _addressService.SaveAddress(cid.Value, request);
            return Ok(new ApiResponse<CustomerAddressDto> { Success = true, Message = "Address saved.", Data = saved });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<CustomerAddressDto> { Success = false, Message = ex.Message });
        }
    }

    [HttpPut("{addressId:long}")]
    public ActionResult<ApiResponse<CustomerAddressDto>> UpdateCustomerAddress(long addressId, [FromBody] SaveCustomerAddressRequest request)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized();
        try
        {
            var updated = _addressService.UpdateAddress(addressId, cid.Value, request);
            if (updated is null) return NotFound(new ApiResponse<CustomerAddressDto> { Success = false, Message = "Address not found." });
            return Ok(new ApiResponse<CustomerAddressDto> { Success = true, Message = "Address updated.", Data = updated });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<CustomerAddressDto> { Success = false, Message = ex.Message });
        }
    }

    [HttpDelete("{addressId:long}")]
    public ActionResult<ApiResponse<bool>> DeleteCustomerAddress(long addressId)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized();
        var ok = _addressService.DeleteAddress(addressId, cid.Value);
        if (!ok) return NotFound(new ApiResponse<bool> { Success = false, Message = "Address not found." });
        return Ok(new ApiResponse<bool> { Success = true, Message = "Address deleted.", Data = true });
    }

    [HttpPost("{addressId:long}/set-default")]
    public ActionResult<ApiResponse<bool>> SetDefaultAddress(long addressId)
    {
        var cid = GetCustomerId();
        if (!cid.HasValue) return Unauthorized();
        var ok = _addressService.SetDefaultAddress(addressId, cid.Value);
        if (!ok) return NotFound(new ApiResponse<bool> { Success = false, Message = "Address not found." });
        return Ok(new ApiResponse<bool> { Success = true, Message = "Default address updated.", Data = true });
    }

    [HttpPost("search")]
    public async Task<ActionResult<ApiResponse<AddressSearchResponse>>> SearchAddressSuggestions(
        [FromBody] AddressSearchRequest request,
        CancellationToken ct)
    {
        var res = await _addressService.SearchSuggestionsAsync(request, ct);
        return Ok(new ApiResponse<AddressSearchResponse> { Success = true, Data = res });
    }

    [HttpPost("reverse-geocode")]
    public async Task<ActionResult<ApiResponse<AddressSuggestionDto>>> GetAddressFromCoordinates(
        [FromBody] ReverseGeocodeRequest request,
        CancellationToken ct)
    {
        var res = await _addressService.ReverseGeocodeAsync(request.Latitude, request.Longitude, ct);
        if (res is null)
            return NotFound(new ApiResponse<AddressSuggestionDto> { Success = false, Message = "Unable to resolve address for coordinates." });
        return Ok(new ApiResponse<AddressSuggestionDto> { Success = true, Data = res });
    }

    [HttpGet("pincode/{pincode}")]
    public async Task<ActionResult<ApiResponse<AddressSuggestionDto>>> LookupPincode(string pincode, CancellationToken ct)
    {
        try
        {
            var res = await _addressService.LookupPincodeAsync(pincode, ct);
            if (res is null)
                return NotFound(new ApiResponse<AddressSuggestionDto> { Success = false, Message = $"No location found for pincode {pincode}." });
            return Ok(new ApiResponse<AddressSuggestionDto> { Success = true, Data = res });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<AddressSuggestionDto> { Success = false, Message = ex.Message });
        }
    }

    [HttpPost("validate")]
    public async Task<ActionResult<ApiResponse<AddressSuggestionDto>>> ValidateAddress(
        [FromBody] SaveCustomerAddressRequest request,
        CancellationToken ct)
    {
        var (isValid, msg, loc) = await _addressService.ValidateAddressAsync(request, ct);
        if (!isValid)
            return BadRequest(new ApiResponse<AddressSuggestionDto> { Success = false, Message = msg });
        return Ok(new ApiResponse<AddressSuggestionDto> { Success = true, Message = msg, Data = loc });
    }
}
