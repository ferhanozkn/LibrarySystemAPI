using AutoMapper;
using LibraryAPI.Application.Dtos.AdminOperationDtos;
using LibraryAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<AdminOperation, AdminOperationDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ActionType, opt => opt.MapFrom(src => src.ActionType))
                .ForMember(dest => dest.ActionDateTime, opt => opt.MapFrom(src => src.ActionDateTime))
                .ForMember(dest => dest.TargetTable, opt => opt.MapFrom(src => src.TargetTable))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));
        }
    }
}

