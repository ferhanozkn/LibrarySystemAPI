using LibraryAPI.Application.Dtos.AdminDtos;
using LibraryAPI.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryAPI.Persistance.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Persistance.Concretes
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }

        public Task<AdminDto> CreateAdminSync(CreateAdminDto createAdminDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAdminSync(Guid Id)
        {
            throw new NotImplementedException();
        }

        public Task<AdminDto> GetAdminByIdSync(Guid Id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<AdminDto>> GetAllAdminsSync()
        {
            var admins = await _context.Admins
                .Select(admin => new AdminDto
                {
                    FirstName = admin.FirstName,
                    LastName = admin.LastName,
                    Username = admin.Username,
                    Email = admin.Email,
                    Password = admin.Password // Note: Password should not be exposed in production code
                })
                .ToListAsync();
            await _context.SaveChangesAsync();
            return admins;
        }

        public Task<bool> IsAdminExistsAsync(Guid Id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAdminSync(Guid Id, UpdateAdminDto updateAdminDto)
        {
            throw new NotImplementedException();
        }
    }
}
