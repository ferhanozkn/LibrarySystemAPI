namespace LibraryAPI.Application.Dtos.LanguageDtos;

public class UpdateLanguageDto
{
    public string LangName { get; set; } = string.Empty;
    public string LangCode { get; set; } = string.Empty; // e.g., "EN" for English, "FR" for French
}