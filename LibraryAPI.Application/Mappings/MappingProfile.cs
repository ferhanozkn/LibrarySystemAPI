using AutoMapper;
using LibraryAPI.Application.Dtos.AdminDtos;
using LibraryAPI.Application.Dtos.AdminOperationDtos;
using LibraryAPI.Application.Dtos.AuthorDtos;
using LibraryAPI.Application.Dtos.BookDtos;
using LibraryAPI.Application.Dtos.BorrowItemDtos;
using LibraryAPI.Application.Dtos.CategoryDtos;
using LibraryAPI.Application.Dtos.ImageDtos;
using LibraryAPI.Application.Dtos.LanguageDtos;
using LibraryAPI.Application.Dtos.PublisherDtos;
using LibraryAPI.Application.Dtos.StockDtos;
using LibraryAPI.Application.Dtos.StudentDtos;
using LibraryAPI.Application.Dtos.WarehouseDtos;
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

            CreateMap<Book, BookDto>().ReverseMap();
            CreateMap<CreateBookDto, Book>();
            CreateMap<UpdateBookDto, Book>();
            CreateMap<Book, ListBookDto>()
                .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));

            CreateMap<BorrowItem, BorrowItemDto>().ReverseMap();
            CreateMap<CreateBorrowItemDto, BorrowItem>();
            CreateMap<UpdateBorrowItemDto, BorrowItem>();

            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

            CreateMap<Language, LanguageDto>().ReverseMap();
            CreateMap<CreateLanguageDto, Language>();
            CreateMap<UpdateLanguageDto, Language>();

            CreateMap<Publisher, PublisherDto>().ReverseMap();
            CreateMap<CreatePublisherDto, Publisher>();
            CreateMap<UpdatePublisherDto, Publisher>();

            CreateMap<Student, StudentDto>().ReverseMap();
            CreateMap<CreateStudentDto, Student>();
            CreateMap<UpdateStudentDto, Student>();

            CreateMap<Image, ImageDto>().ReverseMap();
            CreateMap<CreateImageDto, Image>();
            CreateMap<UpdateImageDto, Image>();
            
            CreateMap<Stock, StockDto>().ReverseMap();
            CreateMap<CreateStockDto, Stock>();
            CreateMap<UpdateStockDto, Stock>();
            
            CreateMap<Warehouse, WarehouseDto>().ReverseMap();
            CreateMap<CreateWarehouseDto, Warehouse>();
            CreateMap<UpdateWarehouseDto, Warehouse>();
        }
    }
}

