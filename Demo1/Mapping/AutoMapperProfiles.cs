using AutoMapper;
using Demo1.Models.Dto;
using Demo1.Models.Model;

namespace Demo1.Mapping
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Accounts, AccountsDTO>();
        }
    }
}
