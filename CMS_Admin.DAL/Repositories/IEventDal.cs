using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IEventDal
    {
        List<EventCategoryDto> GetAllCategories();
        List<EventStatusDto> GetAllStatuses();
        List<EventListItemDto> GetAllEvents(string? searchText, string? category, string? status);
        EventDetailDto? GetEventById(long eventId);
        long CreateEvent(CreateEventRequest request, string ipAddress, string createdBy);
        bool UpdateEvent(long eventId, UpdateEventRequest request, string ipAddress, string updatedBy);
        bool DeleteEvent(long eventId, string deletedBy);
        (bool Success, bool IsActive, string Status) ToggleStatus(long eventId, string updatedBy);
    }
}
