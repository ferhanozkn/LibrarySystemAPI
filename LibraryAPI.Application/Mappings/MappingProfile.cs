using AutoMapper;
using LibraryAPI.Application.Dtos.AdminDtos;
using LibraryAPI.Application.Dtos.AdminOperationDtos;
using LibraryAPI.Application.Dtos.AuthorDtos;
using LibraryAPI.Domain.Entities;

namespace LibraryAPI.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<AdminOperation, AdminOperationDto>().ReverseMap();
            CreateMap<CreateAdminOperationDto, AdminOperation>();
            CreateMap<UpdateAdminOperationDto, AdminOperation>();

            CreateMap<Admin, AdminDto>().ReverseMap();
            CreateMap<CreateAdminDto, Admin>();
            CreateMap<UpdateAdminDto, Admin>();

            CreateMap<Author, AuthorDto>().ReverseMap();
            CreateMap<CreateAuthorDto, Author>();
            CreateMap<UpdateAuthorDto, Author>();

        }
    }
}

