using Agenda.Api.DTOs;
using Agenda.Api.Models;
using Agenda.Api.Repositories;
using AutoMapper;

namespace Agenda.Api.Services
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _repo;
        private readonly IMapper _mapper;

        public ContactService(IContactRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ContactDto> CreateAsync(ContactDto dto, int userId)
        {
            var entity = _mapper.Map<Contact>(dto);
            entity.UserId = userId;
            var created = await _repo.CreateAsync(entity);
            return _mapper.Map<ContactDto>(created);
        }

        public async Task DeleteAsync(int id, int userId)
        {
            var existing = await _repo.GetByIdAsync(id, userId);
            if (existing == null) throw new KeyNotFoundException("Contact not found");
            await _repo.DeleteAsync(existing);
        }

        public async Task<IEnumerable<ContactDto>> GetAllAsync(int userId)
        {
            var list = await _repo.GetAllForUserAsync(userId);
            return _mapper.Map<IEnumerable<ContactDto>>(list);
        }

        public async Task<ContactDto?> GetByIdAsync(int id, int userId)
        {
            var c = await _repo.GetByIdAsync(id, userId);
            return c == null ? null : _mapper.Map<ContactDto>(c);
        }

        public async Task UpdateAsync(ContactDto dto, int userId)
        {
            var existing = await _repo.GetByIdAsync(dto.Id, userId);
            if (existing == null) throw new KeyNotFoundException("Contact not found");

            existing.Name = dto.Name;
            existing.Email = dto.Email;
            existing.Phone = dto.Phone;

            await _repo.UpdateAsync(existing);
        }
    }
}
