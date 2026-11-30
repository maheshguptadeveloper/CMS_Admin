using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class EventDal : IEventDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public EventDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<EventCategoryDto> GetAllCategories()
        {
            var list = new List<EventCategoryDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_EventCategory_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new EventCategoryDto
                {
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                    CategoryCode = reader.GetString(reader.GetOrdinal("CategoryCode")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder"))
                });
            }

            return list;
        }

        public List<EventStatusDto> GetAllStatuses()
        {
            var list = new List<EventStatusDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_EventStatus_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new EventStatusDto
                {
                    StatusId = reader.GetInt32(reader.GetOrdinal("StatusId")),
                    StatusName = reader.GetString(reader.GetOrdinal("StatusName")),
                    StatusCode = reader.GetString(reader.GetOrdinal("StatusCode")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder"))
                });
            }

            return list;
        }

        public List<EventListItemDto> GetAllEvents(string? searchText, string? category, string? status)
        {
            var list = new List<EventListItemDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Event_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 100)
            {
                Value = string.IsNullOrWhiteSpace(searchText) ? DBNull.Value : searchText.Trim()
            });

            cmd.Parameters.Add(new SqlParameter("@Category", SqlDbType.NVarChar, 100)
            {
                Value = string.IsNullOrWhiteSpace(category) || category == "All" ? DBNull.Value : category.Trim()
            });

            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50)
            {
                Value = string.IsNullOrWhiteSpace(status) || status == "All" ? DBNull.Value : status.Trim()
            });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new EventListItemDto
                {
                    EventId = reader.GetInt64(reader.GetOrdinal("EventId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? "Other" : reader.GetString(reader.GetOrdinal("Category")),
                    EventDate = reader.GetDateTime(reader.GetOrdinal("EventDate")),
                    StartTime = reader.IsDBNull(reader.GetOrdinal("StartTime")) ? null : reader.GetString(reader.GetOrdinal("StartTime")),
                    EndTime = reader.IsDBNull(reader.GetOrdinal("EndTime")) ? null : reader.GetString(reader.GetOrdinal("EndTime")),
                    Location = reader.GetString(reader.GetOrdinal("Location")),
                    Organizer = reader.IsDBNull(reader.GetOrdinal("Organizer")) ? null : reader.GetString(reader.GetOrdinal("Organizer")),
                    Image = reader.IsDBNull(reader.GetOrdinal("Image")) ? null : reader.GetString(reader.GetOrdinal("Image")),
                    StatusId = reader.GetInt32(reader.GetOrdinal("StatusId")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                });
            }

            return list;
        }

        public EventDetailDto? GetEventById(long eventId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Event_GetById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@EventId", SqlDbType.BigInt) { Value = eventId });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new EventDetailDto
                {
                    EventId = reader.GetInt64(reader.GetOrdinal("EventId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? "Other" : reader.GetString(reader.GetOrdinal("Category")),
                    EventDate = reader.GetDateTime(reader.GetOrdinal("EventDate")),
                    StartTime = reader.IsDBNull(reader.GetOrdinal("StartTime")) ? null : reader.GetString(reader.GetOrdinal("StartTime")),
                    EndTime = reader.IsDBNull(reader.GetOrdinal("EndTime")) ? null : reader.GetString(reader.GetOrdinal("EndTime")),
                    Location = reader.GetString(reader.GetOrdinal("Location")),
                    Organizer = reader.IsDBNull(reader.GetOrdinal("Organizer")) ? null : reader.GetString(reader.GetOrdinal("Organizer")),
                    Image = reader.IsDBNull(reader.GetOrdinal("Image")) ? null : reader.GetString(reader.GetOrdinal("Image")),
                    StatusId = reader.GetInt32(reader.GetOrdinal("StatusId")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? "ADMIN" : reader.GetString(reader.GetOrdinal("CreatedBy")),
                    UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetString(reader.GetOrdinal("UpdatedBy")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                };
            }

            return null;
        }

        public long CreateEvent(CreateEventRequest request, string ipAddress, string createdBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Event_Create", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.BigInt) { Value = 1 });
            cmd.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.Int) { Value = 1 });
            cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 200) { Value = request.Title.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar) { Value = (object?)request.Description ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@CategoryId", SqlDbType.Int) { Value = request.CategoryId });
            cmd.Parameters.Add(new SqlParameter("@EventDate", SqlDbType.Date) { Value = request.EventDate.Date });
            cmd.Parameters.Add(new SqlParameter("@StartTime", SqlDbType.NVarChar, 20) { Value = (object?)request.StartTime ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@EndTime", SqlDbType.NVarChar, 20) { Value = (object?)request.EndTime ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Location", SqlDbType.NVarChar, 300) { Value = request.Location.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Organizer", SqlDbType.NVarChar, 200) { Value = (object?)request.Organizer ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Image", SqlDbType.NVarChar, 500) { Value = (object?)request.Image ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = string.IsNullOrWhiteSpace(request.Status) ? "Upcoming" : request.Status.Trim() });
            cmd.Parameters.Add(new SqlParameter("@IPAddress", SqlDbType.NVarChar, 64) { Value = ipAddress });
            cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 128) { Value = createdBy });

            conn.Open();
            var result = cmd.ExecuteScalar();
            return Convert.ToInt64(result);
        }

        public bool UpdateEvent(long eventId, UpdateEventRequest request, string ipAddress, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Event_Update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@EventId", SqlDbType.BigInt) { Value = eventId });
            cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 200) { Value = request.Title.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar) { Value = (object?)request.Description ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@CategoryId", SqlDbType.Int) { Value = request.CategoryId });
            cmd.Parameters.Add(new SqlParameter("@EventDate", SqlDbType.Date) { Value = request.EventDate.Date });
            cmd.Parameters.Add(new SqlParameter("@StartTime", SqlDbType.NVarChar, 20) { Value = (object?)request.StartTime ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@EndTime", SqlDbType.NVarChar, 20) { Value = (object?)request.EndTime ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Location", SqlDbType.NVarChar, 300) { Value = request.Location.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Organizer", SqlDbType.NVarChar, 200) { Value = (object?)request.Organizer ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Image", SqlDbType.NVarChar, 500) { Value = (object?)request.Image ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = string.IsNullOrWhiteSpace(request.Status) ? "Upcoming" : request.Status.Trim() });
            cmd.Parameters.Add(new SqlParameter("@IPAddress", SqlDbType.NVarChar, 64) { Value = ipAddress });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });

            conn.Open();
            var rows = Convert.ToInt32(cmd.ExecuteScalar());
            return rows > 0;
        }

        public bool DeleteEvent(long eventId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Event_Delete", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@EventId", SqlDbType.BigInt) { Value = eventId });
            cmd.Parameters.Add(new SqlParameter("@DeletedBy", SqlDbType.NVarChar, 128) { Value = deletedBy });

            conn.Open();
            var rows = Convert.ToInt32(cmd.ExecuteScalar());
            return rows > 0;
        }

        public (bool Success, bool IsActive, string Status) ToggleStatus(long eventId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Event_ToggleStatus", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@EventId", SqlDbType.BigInt) { Value = eventId });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var isActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                var status = reader.GetString(reader.GetOrdinal("Status"));
                return (true, isActive, status);
            }

            return (false, false, "Unknown");
        }
    }
}
