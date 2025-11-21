using Agenda.Api.DTOs;

namespace Agenda.Api.Services
{
    public interface IContactService
    {
        Task<IEnumerable<ContactDto>> GetAllAsync(int userId);
        Task<ContactDto?> GetByIdAsync(int id, int userId);
        Task<ContactDto> CreateAsync(ContactDto dto, int userId);
        Task UpdateAsync(ContactDto dto, int userId);
        Task DeleteAsync(int id, int userId);
    }
}
