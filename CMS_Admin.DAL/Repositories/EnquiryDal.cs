using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class EnquiryDal : IEnquiryDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public EnquiryDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<EnquiryListItemDto> GetAllEnquiries(string? searchText, string? enquiryType, string? status)
        {
            var list = new List<EnquiryListItemDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Enquiry_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SearchText", SqlDbType.NVarChar, 100).Value = (object?)searchText ?? DBNull.Value;
            cmd.Parameters.Add("@EnquiryType", SqlDbType.NVarChar, 50).Value = (object?)enquiryType ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = (object?)status ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new EnquiryListItemDto
                {
                    EnquiryId = reader.GetInt64(reader.GetOrdinal("EnquiryId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    MobileNumber = reader.IsDBNull(reader.GetOrdinal("MobileNumber")) ? null : reader.GetString(reader.GetOrdinal("MobileNumber")),
                    Subject = reader.GetString(reader.GetOrdinal("Subject")),
                    Message = reader.GetString(reader.GetOrdinal("Message")),
                    EnquiryType = reader.GetString(reader.GetOrdinal("EnquiryType")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    Priority = reader.GetString(reader.GetOrdinal("Priority")),
                    AdminNotes = reader.IsDBNull(reader.GetOrdinal("AdminNotes")) ? null : reader.GetString(reader.GetOrdinal("AdminNotes")),
                    RepliedBy = reader.IsDBNull(reader.GetOrdinal("RepliedBy")) ? null : reader.GetString(reader.GetOrdinal("RepliedBy")),
                    DateReplied = reader.IsDBNull(reader.GetOrdinal("DateReplied")) ? null : reader.GetDateTime(reader.GetOrdinal("DateReplied")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                });
            }

            return list;
        }

        public EnquiryDetailDto? GetEnquiryById(long enquiryId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Enquiry_GetById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@EnquiryId", SqlDbType.BigInt).Value = enquiryId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new EnquiryDetailDto
            {
                EnquiryId = reader.GetInt64(reader.GetOrdinal("EnquiryId")),
                CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                MobileNumber = reader.IsDBNull(reader.GetOrdinal("MobileNumber")) ? null : reader.GetString(reader.GetOrdinal("MobileNumber")),
                Subject = reader.GetString(reader.GetOrdinal("Subject")),
                Message = reader.GetString(reader.GetOrdinal("Message")),
                EnquiryType = reader.GetString(reader.GetOrdinal("EnquiryType")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                Priority = reader.GetString(reader.GetOrdinal("Priority")),
                AdminNotes = reader.IsDBNull(reader.GetOrdinal("AdminNotes")) ? null : reader.GetString(reader.GetOrdinal("AdminNotes")),
                RepliedBy = reader.IsDBNull(reader.GetOrdinal("RepliedBy")) ? null : reader.GetString(reader.GetOrdinal("RepliedBy")),
                DateReplied = reader.IsDBNull(reader.GetOrdinal("DateReplied")) ? null : reader.GetDateTime(reader.GetOrdinal("DateReplied")),
                DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetString(reader.GetOrdinal("UpdatedBy")),
                Id = reader.GetString(reader.GetOrdinal("Id"))
            };
        }

        public long CreateEnquiry(CreateEnquiryRequest request, string ipAddress)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Enquiry_Create", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CompanyId", SqlDbType.BigInt).Value = 1;
            cmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = 1;
            cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = request.FullName.Trim();
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = request.Email.Trim().ToLowerInvariant();
            cmd.Parameters.Add("@MobileNumber", SqlDbType.NVarChar, 30).Value = (object?)request.MobileNumber?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Subject", SqlDbType.NVarChar, 250).Value = request.Subject.Trim();
            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, -1).Value = request.Message.Trim();
            cmd.Parameters.Add("@EnquiryType", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(request.EnquiryType) ? "General" : request.EnquiryType.Trim();
            cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(request.Priority) ? "Normal" : request.Priority.Trim();
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;

            var newIdParam = cmd.Parameters.Add("@NewEnquiryId", SqlDbType.BigInt);
            newIdParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt64(newIdParam.Value);
        }

        public bool UpdateEnquiryStatus(long enquiryId, UpdateEnquiryStatusRequest request, string ipAddress, string repliedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Enquiry_UpdateStatus", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@EnquiryId", SqlDbType.BigInt).Value = enquiryId;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = request.Status.Trim();
            cmd.Parameters.Add("@AdminNotes", SqlDbType.NVarChar, -1).Value = (object?)request.AdminNotes?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@RepliedBy", SqlDbType.NVarChar, 128).Value = repliedBy;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;

            var rowsParam = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
            rowsParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(rowsParam.Value) > 0;
        }

        public bool DeleteEnquiry(long enquiryId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Enquiry_Delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@EnquiryId", SqlDbType.BigInt).Value = enquiryId;
            cmd.Parameters.Add("@DeletedBy", SqlDbType.NVarChar, 128).Value = deletedBy;

            var rowsParam = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
            rowsParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(rowsParam.Value) > 0;
        }
    }
}
