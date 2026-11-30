using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IUserDal
    {
        List<UserListItemDto> GetAllUsers(string? searchText, string? status, long? roleId);
        UserDetailDto? GetUserById(long userId);
        long CreateUser(CreateUserRequest request, string passwordHash, string passwordSalt, string ipAddress, string createdBy);
        bool UpdateUser(long userId, UpdateUserRequest request, string? passwordHash, string? passwordSalt, string ipAddress, string updatedBy);
        bool DeleteUser(long userId, string deletedBy);
        List<RoleDropdownItem> GetRoles();
    }
}
