using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class EventService : IEventService
    {
        private readonly IEventDal _eventDal;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public EventService(IEventDal eventDal, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _eventDal = eventDal;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        public List<EventCategoryDto> GetAllCategories()
        {
            return _eventDal.GetAllCategories();
        }

        public List<EventStatusDto> GetAllStatuses()
        {
            return _eventDal.GetAllStatuses();
        }

        public List<EventListItemDto> GetAllEvents(string? searchText, string? category, string? status)
        {
            return _eventDal.GetAllEvents(searchText, category, status);
        }

        public EventDetailDto? GetEventById(long eventId)
        {
            return _eventDal.GetEventById(eventId);
        }

        public (bool Success, string Message, long? NewEventId) CreateEvent(CreateEventRequest request, string ipAddress, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2 || request.Title.Trim().Length > 200)
                return (false, "Event title must be between 2 and 200 characters long.", null);

            if (request.CategoryId <= 0)
                return (false, "Please select an event category.", null);

            if (string.IsNullOrWhiteSpace(request.Location))
                return (false, "Event location is required.", null);

            try
            {
                // Save base64 image if uploaded directly as data URI
                if (!string.IsNullOrWhiteSpace(request.Image))
                {
                    request.Image = _imageStorageService.SaveBase64Image(request.Image, "events") ?? request.Image;
                }

                var newEventId = _eventDal.CreateEvent(request, ipAddress, createdBy);
                _logger.LogInformation($"Event '{request.Title}' (ID: {newEventId}) created successfully by {createdBy}.", nameof(EventService));
                return (true, "Event created successfully.", newEventId);
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error creating event '{request.Title}'", ex, nameof(EventService));
                return (false, ex.Message, null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error creating event '{request.Title}'", ex, nameof(EventService));
                return (false, "Failed to create event. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdateEvent(long eventId, UpdateEventRequest request, string ipAddress, string updatedBy)
        {
            if (eventId <= 0)
                return (false, "Invalid Event ID.");

            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2 || request.Title.Trim().Length > 200)
                return (false, "Event title must be between 2 and 200 characters long.");

            if (request.CategoryId <= 0)
                return (false, "Please select an event category.");

            if (string.IsNullOrWhiteSpace(request.Location))
                return (false, "Event location is required.");

            try
            {
                if (!string.IsNullOrWhiteSpace(request.Image))
                {
                    request.Image = _imageStorageService.SaveBase64Image(request.Image, "events") ?? request.Image;
                }

                var success = _eventDal.UpdateEvent(eventId, request, ipAddress, updatedBy);
                if (success)
                {
                    _logger.LogInformation($"Event ID {eventId} ('{request.Title}') updated successfully by {updatedBy}.", nameof(EventService));
                    return (true, "Event updated successfully.");
                }

                return (false, "Event not found or no changes made.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error updating event ID {eventId}", ex, nameof(EventService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error updating event ID {eventId}", ex, nameof(EventService));
                return (false, "Failed to update event. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeleteEvent(long eventId, string deletedBy)
        {
            if (eventId <= 0)
                return (false, "Invalid Event ID.");

            try
            {
                var success = _eventDal.DeleteEvent(eventId, deletedBy);
                if (success)
                {
                    _logger.LogInformation($"Event ID {eventId} deleted successfully by {deletedBy}.", nameof(EventService));
                    return (true, "Event deleted successfully.");
                }

                return (false, "Event not found or already deleted.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting event ID {eventId}", ex, nameof(EventService));
                return (false, "Failed to delete event.");
            }
        }

        public (bool Success, string Message, bool IsActive, string Status) ToggleStatus(long eventId, string updatedBy)
        {
            if (eventId <= 0)
                return (false, "Invalid Event ID.", false, "Unknown");

            try
            {
                var result = _eventDal.ToggleStatus(eventId, updatedBy);
                if (result.Success)
                {
                    _logger.LogInformation($"Event ID {eventId} status toggled (IsActive: {result.IsActive}) by {updatedBy}.", nameof(EventService));
                    return (true, "Event status toggled successfully.", result.IsActive, result.Status);
                }

                return (false, "Event not found.", false, "Unknown");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling status for event ID {eventId}", ex, nameof(EventService));
                return (false, "Failed to toggle event status.", false, "Unknown");
            }
        }
    }
}
