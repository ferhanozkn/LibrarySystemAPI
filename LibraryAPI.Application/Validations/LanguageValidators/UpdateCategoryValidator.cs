using FluentValidation;
using LibraryAPI.Application.Dtos.LanguageDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Validations.LanguageValidators
{
    public class UpdateCategoryValidator : AbstractValidator<UpdateLanguageDto>
    {
        private static readonly string[] Languages = {"İngilizce","İtalyanca","Almanca","Fransızca","İspanyolca",
            "Rusça","Türkçe","Portekizce","Çince","Japonca","Danca","Felemenkçe","Arapça"};
        private static readonly string[] LanguageCodes = { "ENG", "IT", "DE", "FR", "ES", "RU", "TR", "PT", "CHN", "JPN", "DK", "NL", "AR" };

        private static readonly Dictionary<string, string> CodeToName =
            Enumerable.Range(0, Languages.Length)
                      .ToDictionary(i => LanguageCodes[i], i => Languages[i]);
        public UpdateCategoryValidator() {
            RuleLevelCascadeMode = CascadeMode.Stop;
            RuleFor(x => x.LangName).NotEmpty().WithMessage("Dil kısmı doldurulmalıdır!!!");

            RuleFor(x => x.LangCode)
                .NotEmpty().WithMessage("Dil kodu doldurulmalıdır!!!")
                .Must(code => code != null && CodeToName.ContainsKey(code))
                .WithMessage($"Geçersiz dil kodu. Kabul edilenler: {string.Join(", ", LanguageCodes)}");

            RuleFor(x => x)
                .Must(x =>
                {
                    if (string.IsNullOrWhiteSpace(x.LangCode) || string.IsNullOrWhiteSpace(x.LangName))
                        return true; // Boşluk hatasını üstteki kurallar verecek
                    var code = x.LangCode.Trim().ToUpperInvariant();
                    var name = x.LangName.Trim();
                    return CodeToName.TryGetValue(code, out var expectedName)
                           && string.Equals(expectedName, name, StringComparison.CurrentCultureIgnoreCase);
                })
                .WithMessage(x =>
                {
                    var code = x.LangCode?.Trim().ToUpperInvariant();
                    var expected = code != null && CodeToName.TryGetValue(code, out var n) ? n : "bilinmiyor";
                    return $"Dil kodu ile dil adı eşleşmiyor. '{code}' kodu '{expected}' diline aittir.";
                });
        }
    }
}
