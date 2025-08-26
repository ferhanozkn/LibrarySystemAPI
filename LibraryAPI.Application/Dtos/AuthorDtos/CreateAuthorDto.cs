namespace LibraryAPI.Application.Dtos.AuthorDtos;

public class CreateAuthorDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Citizenship { get; set; } = string.Empty;
}