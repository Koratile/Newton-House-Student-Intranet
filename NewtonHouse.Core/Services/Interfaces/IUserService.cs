#nullable disable
using NewtonHouse.Core.Dtos.User;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllAsync();
    Task<UserDto> GetByIdAsync(int id);
    Task<UserDto> GetByUsernameAsync(string username);
    Task<UserDto> CreateAsync(CreateUserDto dto);
    Task<bool> UpdateAsync(UpdateUserDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> AuthenticateAsync(LoginDto dto);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
}