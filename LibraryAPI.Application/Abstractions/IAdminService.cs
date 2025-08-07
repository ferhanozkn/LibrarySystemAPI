using LibraryAPI.Application.Dtos.AdminDtos;

namespace LibraryAPI.Application.Abstractions
{
    public interface IAdminService
    {
        Task<bool> UpdateAdminSync(Guid Id,UpdateAdminDto updateAdminDto);
        Task<AdminDto> CreateAdminSync(CreateAdminDto createAdminDto);
        Task<bool> DeleteAdminSync(Guid Id);
        Task<AdminDto> GetAdminByIdSync(Guid Id);
        Task<IEnumerable<AdminDto>> GetAllAdminsSync();
        Task<bool> IsAdminExistsAsync(Guid Id);
    }
}
