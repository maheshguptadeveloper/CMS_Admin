using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class UserService : IUserService
    {
        private static readonly Regex UserNameRegex = new(@"^[a-zA-Z0-9._-]+$", RegexOptions.Compiled);
        private static readonly Regex EmailRegex = new(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", RegexOptions.Compiled);
        private static readonly Regex MobileRegex = new(@"^[0-9]{10}$", RegexOptions.Compiled);
        private static readonly Regex PasswordRegex = new(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#^]).{8,100}$", RegexOptions.Compiled);

        private readonly IUserDal _userDal;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public UserService(IUserDal userDal, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _userDal = userDal;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        public List<UserListItemDto> GetAllUsers(string? searchText, string? status, long? roleId)
        {
            return _userDal.GetAllUsers(searchText, status, roleId);
        }

        public UserDetailDto? GetUserById(long userId)
        {
            return _userDal.GetUserById(userId);
        }

        public (bool Success, string Message, long? NewUserId) CreateUser(CreateUserRequest request, string ipAddress, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.UserName) || request.UserName.Trim().Length < 3 || request.UserName.Trim().Length > 50)
                return (false, "Username must be between 3 and 50 characters long.", null);

            if (!UserNameRegex.IsMatch(request.UserName.Trim()))
                return (false, "Username can only contain alphanumeric characters, dots (.), underscores (_), and hyphens (-).", null);

            if (string.IsNullOrWhiteSpace(request.Email) || !EmailRegex.IsMatch(request.Email.Trim()))
                return (false, "Please enter a valid email address.", null);

            if (string.IsNullOrWhiteSpace(request.Password) || !PasswordRegex.IsMatch(request.Password))
                return (false, "Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one number, and one special character (@$!%*?&#^).", null);

            if (!string.IsNullOrWhiteSpace(request.MobileNumber) && !MobileRegex.IsMatch(request.MobileNumber.Trim()))
                return (false, "Mobile number must be a valid 10-digit number.", null);

            if (request.RoleId <= 0)
                return (false, "Please select a valid role.", null);

            try
            {
                request.ProfileImage = _imageStorageService.SaveBase64Image(request.ProfileImage, "users");
                var passwordHash = PasswordSecurity.HashPassword(request.Password);
                var newUserId = _userDal.CreateUser(request, passwordHash, string.Empty, ipAddress, createdBy);

                _logger.LogInformation($"User '{request.UserName}' (ID: {newUserId}) created successfully by {createdBy}.", nameof(UserService));
                return (true, "User created successfully.", newUserId);
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error creating user '{request.UserName}'", ex, nameof(UserService));
                return (false, ex.Message, null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error creating user '{request.UserName}'", ex, nameof(UserService));
                return (false, "Failed to create user. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdateUser(long userId, UpdateUserRequest request, string ipAddress, string updatedBy)
        {
            if (userId <= 0)
                return (false, "Invalid User ID.");

            if (string.IsNullOrWhiteSpace(request.UserName) || request.UserName.Trim().Length < 3 || request.UserName.Trim().Length > 50)
                return (false, "Username must be between 3 and 50 characters long.");

            if (!UserNameRegex.IsMatch(request.UserName.Trim()))
                return (false, "Username can only contain alphanumeric characters, dots (.), underscores (_), and hyphens (-).");

            if (string.IsNullOrWhiteSpace(request.Email) || !EmailRegex.IsMatch(request.Email.Trim()))
                return (false, "Please enter a valid email address.");

            if (!string.IsNullOrWhiteSpace(request.MobileNumber) && !MobileRegex.IsMatch(request.MobileNumber.Trim()))
                return (false, "Mobile number must be a valid 10-digit number.");

            if (request.RoleId <= 0)
                return (false, "Please select a valid role.");

            try
            {
                request.ProfileImage = _imageStorageService.SaveBase64Image(request.ProfileImage, "users");
                string? passwordHash = null;
                if (!string.IsNullOrWhiteSpace(request.Password))
                {
                    if (!PasswordRegex.IsMatch(request.Password))
                        return (false, "Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one number, and one special character (@$!%*?&#^).");
                    passwordHash = PasswordSecurity.HashPassword(request.Password);
                }

                var success = _userDal.UpdateUser(userId, request, passwordHash, null, ipAddress, updatedBy);
                if (success)
                {
                    _logger.LogInformation($"User ID {userId} updated successfully by {updatedBy}.", nameof(UserService));
                    return (true, "User updated successfully.");
                }
                return (false, "User not found or no changes made.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error updating user ID {userId}", ex, nameof(UserService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error updating user ID {userId}", ex, nameof(UserService));
                return (false, "Failed to update user. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeleteUser(long userId, string deletedBy)
        {
            if (userId <= 0)
                return (false, "Invalid User ID.");

            if (userId == 1)
                return (false, "Cannot delete primary Administrator account.");

            try
            {
                var success = _userDal.DeleteUser(userId, deletedBy);
                if (success)
                {
                    _logger.LogInformation($"User ID {userId} deleted by {deletedBy}.", nameof(UserService));
                    return (true, "User deleted successfully.");
                }
                return (false, "User not found.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error deleting user ID {userId}", ex, nameof(UserService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error deleting user ID {userId}", ex, nameof(UserService));
                return (false, "Failed to delete user. Please check server logs.");
            }
        }

        public List<RoleDropdownItem> GetRoles()
        {
            return _userDal.GetRoles();
        }
    }
}
