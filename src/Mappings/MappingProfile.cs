using Agenda.Api.DTOs;
using Agenda.Api.Models;
using AutoMapper;

namespace Agenda.Api.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Contact, ContactDto>().ReverseMap();
            CreateMap<User, UserDto>();
        }
    }
}
