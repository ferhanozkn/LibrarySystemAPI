using LibraryAPI.Application.Dtos.AdminOperationDtos;
using LibraryAPI.Domain.Entities;

namespace LibraryAPI.Application.Dtos.AdminDtos;

public class AdminDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}