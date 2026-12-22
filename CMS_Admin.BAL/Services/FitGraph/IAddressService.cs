using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph;

public interface IAddressService
{
    List<CustomerAddressDto> GetCustomerAddresses(long customerId);
    CustomerAddressDto? GetAddressById(long addressId, long customerId);
    CustomerAddressDto SaveAddress(long customerId, SaveCustomerAddressRequest request);
    CustomerAddressDto? UpdateAddress(long addressId, long customerId, SaveCustomerAddressRequest request);
    bool DeleteAddress(long addressId, long customerId);
    bool SetDefaultAddress(long addressId, long customerId);
    Task<AddressSearchResponse> SearchSuggestionsAsync(AddressSearchRequest request, CancellationToken ct = default);
    Task<AddressSuggestionDto?> ReverseGeocodeAsync(decimal latitude, decimal longitude, CancellationToken ct = default);
    Task<AddressSuggestionDto?> LookupPincodeAsync(string pincode, CancellationToken ct = default);
    Task<(bool IsValid, string Message, AddressSuggestionDto? VerifiedLocation)> ValidateAddressAsync(SaveCustomerAddressRequest request, CancellationToken ct = default);
}
