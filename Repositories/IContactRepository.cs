using Agenda.Api.Models;

namespace Agenda.Api.Repositories
{
    public interface IContactRepository
    {
        Task<IEnumerable<Contact>> GetAllForUserAsync(int userId);
        Task<Contact?> GetByIdAsync(int id, int userId);
        Task<Contact> CreateAsync(Contact contact);
        Task UpdateAsync(Contact contact);
        Task DeleteAsync(Contact contact);
    }
}
