using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IEventService
    {
        List<EventCategoryDto> GetAllCategories();
        List<EventStatusDto> GetAllStatuses();
        List<EventListItemDto> GetAllEvents(string? searchText, string? category, string? status);
        EventDetailDto? GetEventById(long eventId);
        (bool Success, string Message, long? NewEventId) CreateEvent(CreateEventRequest request, string ipAddress, string createdBy);
        (bool Success, string Message) UpdateEvent(long eventId, UpdateEventRequest request, string ipAddress, string updatedBy);
        (bool Success, string Message) DeleteEvent(long eventId, string deletedBy);
        (bool Success, string Message, bool IsActive, string Status) ToggleStatus(long eventId, string updatedBy);
    }
}
