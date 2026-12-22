using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models.FitGraph;

public class CustomerAddressDto
{
    public long AddressId { get; set; }
    public long CustomerId { get; set; }
    public string AddressType { get; set; } = "Home";
    public string Country { get; set; } = "India";
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string? Street { get; set; }
    public string? BuildingName { get; set; }
    public string? FlatNumber { get; set; }
    public string? Landmark { get; set; }
    public string Pincode { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string? AlternateMobileNumber { get; set; }
    public string CompleteAddress { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
}

public class SaveCustomerAddressRequest
{
    [Required, MaxLength(30)]
    public string AddressType { get; set; } = "Home";
    [Required, MaxLength(120)]
    public string Country { get; set; } = "India";
    [Required, MaxLength(120)]
    public string State { get; set; } = string.Empty;
    [Required, MaxLength(120)]
    public string City { get; set; } = string.Empty;
    [Required, MaxLength(200)]
    public string Area { get; set; } = string.Empty;
    [MaxLength(250)]
    public string? Street { get; set; }
    [MaxLength(200)]
    public string? BuildingName { get; set; }
    [MaxLength(100)]
    public string? FlatNumber { get; set; }
    [MaxLength(250)]
    public string? Landmark { get; set; }
    [Required, MaxLength(20)]
    public string Pincode { get; set; } = string.Empty;
    [Range(-90, 90)]
    public decimal Latitude { get; set; }
    [Range(-180, 180)]
    public decimal Longitude { get; set; }
    [Required, MaxLength(150)]
    public string ContactName { get; set; } = string.Empty;
    [Required, MaxLength(25)]
    public string MobileNumber { get; set; } = string.Empty;
    [MaxLength(25)]
    public string? AlternateMobileNumber { get; set; }
    [MaxLength(1000)]
    public string? CompleteAddress { get; set; }
    public bool IsDefault { get; set; }
}

public class AddressSearchRequest
{
    [Required, MinLength(3), MaxLength(500)]
    public string Query { get; set; } = string.Empty;
    public bool UseAiParser { get; set; } = true;
}

public class ReverseGeocodeRequest
{
    [Range(-90, 90)]
    public decimal Latitude { get; set; }
    [Range(-180, 180)]
    public decimal Longitude { get; set; }
}

public class ParsedAddressDto
{
    public string? FlatNumber { get; set; }
    public string? BuildingName { get; set; }
    public string? Street { get; set; }
    public string? Area { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? Pincode { get; set; }
    public string ParserUsed { get; set; } = "Rule";
}

public class AddressSuggestionDto
{
    public string DisplayName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string? Street { get; set; }
    public string? BuildingName { get; set; }
    public string? FlatNumber { get; set; }
    public string Pincode { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string Provider { get; set; } = "Nominatim";
}

public class AddressSearchResponse
{
    public ParsedAddressDto? ParsedInput { get; set; }
    public List<AddressSuggestionDto> Suggestions { get; set; } = new();
}

public class StoreDto
{
    public long StoreId { get; set; }
    public string StoreCode { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public string AddressLine { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Pincode { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string OpeningTime { get; set; } = "07:00";
    public string ClosingTime { get; set; } = "23:30";
    public bool IsExpressEnabled { get; set; }
    public bool IsActive { get; set; }
}

public class DeliveryConfigurationDto
{
    public long ConfigurationId { get; set; }
    public long StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public bool IsExpressDeliveryEnabled { get; set; }
    public int MaximumDeliveryTimeMinutes { get; set; }
    public decimal DeliveryRadiusKm { get; set; }
    public decimal StandardDeliveryCharges { get; set; }
    public decimal ExpressDeliveryCharges { get; set; }
    public decimal MinimumOrderValue { get; set; }
    public int PreparationTimeMinutes { get; set; }
    public int PickingPackingTimeMinutes { get; set; }
    public bool RequireAvailablePartner { get; set; }
    public int StandardEstimatedHours { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateDeliveryConfigurationRequest
{
    public long StoreId { get; set; }
    public bool IsExpressDeliveryEnabled { get; set; }
    [Range(5, 60)]
    public int MaximumDeliveryTimeMinutes { get; set; } = 10;
    [Range(0.5, 50)]
    public decimal DeliveryRadiusKm { get; set; } = 5m;
    [Range(0, 5000)]
    public decimal StandardDeliveryCharges { get; set; } = 49m;
    [Range(0, 5000)]
    public decimal ExpressDeliveryCharges { get; set; } = 29m;
    [Range(0, 100000)]
    public decimal MinimumOrderValue { get; set; } = 199m;
    [Range(0, 30)]
    public int PreparationTimeMinutes { get; set; } = 2;
    [Range(0, 30)]
    public int PickingPackingTimeMinutes { get; set; } = 2;
    public bool RequireAvailablePartner { get; set; } = true;
    [Range(1, 240)]
    public int StandardEstimatedHours { get; set; } = 24;
    public bool StoreExpressEnabled { get; set; } = true;
    public string OpeningTime { get; set; } = "07:00";
    public string ClosingTime { get; set; } = "23:30";
}

public class ExpressEligibilityItemRequest
{
    public long ProductId { get; set; }
    public int Quantity { get; set; } = 1;
}

public class ExpressEligibilityRequest
{
    public long? AddressId { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public decimal OrderSubtotal { get; set; }
    public List<ExpressEligibilityItemRequest> Items { get; set; } = new();
}

public class DeliveryOptionDto
{
    public string DeliveryType { get; set; } = "Standard"; // Standard | Express
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public string? UnavailableReason { get; set; }
    public decimal DeliveryCharges { get; set; }
    public int EstimatedMinutes { get; set; }
    public DateTime ExpectedDeliveryUtc { get; set; }
    public long? StoreId { get; set; }
    public string? StoreName { get; set; }
    public decimal? DistanceKm { get; set; }
}

public class DeliveryOptionsResponse
{
    public bool ExpressEligible { get; set; }
    public string ExpressMessage { get; set; } = string.Empty;
    public StoreDto? NearestStore { get; set; }
    public List<DeliveryOptionDto> Options { get; set; } = new();
}

public class DeliveryPartnerDto
{
    public long DeliveryPartnerId { get; set; }
    public long? StoreId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string VehicleType { get; set; } = "Bike";
    public string? VehicleNumber { get; set; }
    public string AvailabilityStatus { get; set; } = "Available";
    public decimal? CurrentLatitude { get; set; }
    public decimal? CurrentLongitude { get; set; }
    public DateTime? LastLocationUtc { get; set; }
    public bool IsSimulated { get; set; }
    public bool IsActive { get; set; }
}

public class CreateDeliveryPartnerRequest
{
    public long? StoreId { get; set; }
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    [Required, MaxLength(25)]
    public string MobileNumber { get; set; } = string.Empty;
    [MaxLength(50)]
    public string VehicleType { get; set; } = "Bike";
    [MaxLength(50)]
    public string? VehicleNumber { get; set; }
}

public class AssignDeliveryPartnerRequest
{
    [Required]
    public long OrderId { get; set; }
    [Required]
    public long DeliveryPartnerId { get; set; }
}

public class UpdateDeliveryStatusRequest
{
    [Required]
    public long OrderId { get; set; }
    [Required, MaxLength(50)]
    public string DeliveryStatus { get; set; } = string.Empty;
    [MaxLength(500)]
    public string? Remarks { get; set; }
    public long? PartnerId { get; set; }
}

public class UpdateDeliveryLocationRequest
{
    [Required]
    public long OrderId { get; set; }
    [Required]
    public long DeliveryPartnerId { get; set; }
    [Range(-90, 90)]
    public decimal Latitude { get; set; }
    [Range(-180, 180)]
    public decimal Longitude { get; set; }
    public decimal? SpeedKmh { get; set; }
    public decimal? Heading { get; set; }
}

public class DeliveryStatusHistoryDto
{
    public long HistoryId { get; set; }
    public long OrderId { get; set; }
    public string DeliveryStatus { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
    public bool IsSimulated { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class LiveLocationDto
{
    public long OrderId { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal? SpeedKmh { get; set; }
    public decimal? Heading { get; set; }
    public DateTime RecordedDate { get; set; }
    public bool IsSimulated { get; set; }
}

public class RoutePointDto
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}

public class DeliveryRouteDto
{
    public decimal DistanceKm { get; set; }
    public int DurationMinutes { get; set; }
    public string Provider { get; set; } = "OSRM";
    public List<RoutePointDto> Coordinates { get; set; } = new();
}

public class OrderTrackingDetailsDto
{
    public long OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public string DeliveryType { get; set; } = "Standard";
    public string DeliveryStatus { get; set; } = "Order Placed";
    public decimal DeliveryCharges { get; set; }
    public decimal TotalAmount { get; set; }
    public string CurrencyCode { get; set; } = "INR";
    public int? EstimatedDeliveryMinutes { get; set; }
    public DateTime? EstimatedArrivalUtc { get; set; }
    public bool IsDemoDelivery { get; set; }
    public bool LiveTrackingVisible { get; set; }
    public string? TrackingNotice { get; set; }
    public CustomerAddressDto? DeliveryAddress { get; set; }
    public StoreDto? Store { get; set; }
    public DeliveryPartnerDto? DeliveryPartner { get; set; }
    public LiveLocationDto? CurrentLocation { get; set; }
    public DeliveryRouteDto? Route { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
    public List<DeliveryStatusHistoryDto> Timeline { get; set; } = new();
}

public class PartnerAssignedOrderDto
{
    public long AssignmentId { get; set; }
    public long OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string DeliveryType { get; set; } = string.Empty;
    public string DeliveryStatus { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerMobile { get; set; } = string.Empty;
    public string DeliveryAddressText { get; set; } = string.Empty;
    public decimal CustomerLat { get; set; }
    public decimal CustomerLng { get; set; }
    public decimal StoreLat { get; set; }
    public decimal StoreLng { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
}

public class DeliveryProviderConfigDto
{
    public int ProviderConfigId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string? ModelOrProfile { get; set; }
    public bool IsEnabled { get; set; }
}

public class DemoSimulationStateDto
{
    public long OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string State { get; set; } = "Idle"; // Idle, Running, Paused, Completed, Stopped
    public string CurrentStatus { get; set; } = string.Empty;
    public int StepIndex { get; set; }
    public int TotalSteps { get; set; }
    public decimal? CurrentLatitude { get; set; }
    public decimal? CurrentLongitude { get; set; }
    public int RemainingMinutes { get; set; }
    public bool IsDemo { get; set; } = true;
}

public class AdminDeliveryOrderSummaryDto
{
    public long OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string DeliveryType { get; set; } = string.Empty;
    public string DeliveryStatus { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public long? StoreId { get; set; }
    public long? DeliveryPartnerId { get; set; }
    public string? PartnerName { get; set; }
    public bool IsDemoDelivery { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
