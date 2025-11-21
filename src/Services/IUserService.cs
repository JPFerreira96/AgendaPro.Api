using Agenda.Api.DTOs;

namespace Agenda.Api.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> UpdateAsync(int id, UpdateUserRequest model);
    }
}