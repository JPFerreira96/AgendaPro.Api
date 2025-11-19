using Agenda.Api.Data;
using Agenda.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _db;
        public ContactRepository(AppDbContext db) { _db = db; }

        public async Task<Contact> CreateAsync(Contact contact)
        {
            _db.Contacts.Add(contact);
            await _db.SaveChangesAsync();
            return contact;
        }

        public async Task DeleteAsync(Contact contact)
        {
            _db.Contacts.Remove(contact);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Contact>> GetAllForUserAsync(int userId)
        {
            return await _db.Contacts.Where(c => c.UserId == userId).ToListAsync();
        }

        public async Task<Contact?> GetByIdAsync(int id, int userId)
        {
            return await _db.Contacts.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        }

        public async Task UpdateAsync(Contact contact)
        {
            _db.Contacts.Update(contact);
            await _db.SaveChangesAsync();
        }
    }
}
