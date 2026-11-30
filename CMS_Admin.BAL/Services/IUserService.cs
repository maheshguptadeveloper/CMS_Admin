using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IUserService
    {
        List<UserListItemDto> GetAllUsers(string? searchText, string? status, long? roleId);
        UserDetailDto? GetUserById(long userId);
        (bool Success, string Message, long? NewUserId) CreateUser(CreateUserRequest request, string ipAddress, string createdBy);
        (bool Success, string Message) UpdateUser(long userId, UpdateUserRequest request, string ipAddress, string updatedBy);
        (bool Success, string Message) DeleteUser(long userId, string deletedBy);
        List<RoleDropdownItem> GetRoles();
    }
}
