using FluentValidation;
using LibraryAPI.Application.Dtos.PublisherDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Validations.PublisherValidators
{
    public class UpdatePublisherValidator : AbstractValidator<UpdatePublisherDto>
    {
        private static readonly Dictionary<string, HashSet<string>> AllowedCitiesByCountry =
    new(StringComparer.Ordinal) // birebir, kültürsüz karşılaştırma istedin
    {
            // ——— Büyük ülkeler
            { "Türkiye", new(new[] { "Ankara", "İstanbul", "İzmir" }, StringComparer.Ordinal) },
            { "Amerika Birleşik Devletleri", new(new[] { "New York", "Los Angeles", "Chicago" }, StringComparer.Ordinal) },
            { "Çin", new(new[] { "Pekin", "Şanghay", "Guangzhou" }, StringComparer.Ordinal) },
            { "Rusya", new(new[] { "Moskova", "Saint Petersburg", "Novosibirsk" }, StringComparer.Ordinal) },
            { "Almanya", new(new[] { "Berlin", "Münih", "Hamburg" }, StringComparer.Ordinal) },
            { "Birleşik Krallık", new(new[] { "Londra", "Manchester", "Birmingham" }, StringComparer.Ordinal) },
            { "Fransa", new(new[] { "Paris", "Marsilya", "Lyon" }, StringComparer.Ordinal) },
            { "Japonya", new(new[] { "Tokyo", "Osaka", "Kyoto" }, StringComparer.Ordinal) },
            { "Hindistan", new(new[] { "Yeni Delhi", "Mumbai", "Kalküta" }, StringComparer.Ordinal) },
            { "Brezilya", new(new[] { "Rio de Janeiro", "Sao Paulo", "Brasilia" }, StringComparer.Ordinal) },

            // ——— Diğerleri (tek başkent veya verdiğin şehir)
            { "Afganistan", new(new[] { "Kabil" }, StringComparer.Ordinal) },
            { "Avusturya", new(new[] { "Viyana" }, StringComparer.Ordinal) },
            { "Azerbaycan", new(new[] { "Bakü" }, StringComparer.Ordinal) },
            { "Belçika", new(new[] { "Brüksel" }, StringComparer.Ordinal) },
            { "Bulgaristan", new(new[] { "Sofya" }, StringComparer.Ordinal) },
            { "Kanada", new(new[] { "Ottawa" }, StringComparer.Ordinal) },
            { "Güney Afrika", new(new[] { "Pretoria" }, StringComparer.Ordinal) },
            { "Güney Kore", new(new[] { "Seul" }, StringComparer.Ordinal) },
            { "Arnavutluk", new(new[] { "Tiran" }, StringComparer.Ordinal) },
            { "Lübnan", new(new[] { "Beyrut" }, StringComparer.Ordinal) },
            { "Portekiz", new(new[] { "Lizbon" }, StringComparer.Ordinal) },
            { "Polonya", new(new[] { "Varşova" }, StringComparer.Ordinal) },
            { "İspanya", new(new[] { "Madrid" }, StringComparer.Ordinal) },
            { "İtalya", new(new[] { "Roma" }, StringComparer.Ordinal) },
            { "İsviçre", new(new[] { "Bern" }, StringComparer.Ordinal) },
            { "Norveç", new(new[] { "Oslo" }, StringComparer.Ordinal) },
            { "İsveç", new(new[] { "Stockholm" }, StringComparer.Ordinal) },
            { "Finlandiya", new(new[] { "Helsinki" }, StringComparer.Ordinal) },
            { "Hollanda", new(new[] { "Amsterdam" }, StringComparer.Ordinal) },
            { "İrlanda", new(new[] { "Dublin" }, StringComparer.Ordinal) },
            { "Yunanistan", new(new[] { "Atina" }, StringComparer.Ordinal) },
            { "Macaristan", new(new[] { "Budapeşte" }, StringComparer.Ordinal) },
            { "Çekya", new(new[] { "Prag" }, StringComparer.Ordinal) },
            { "Slovakya", new(new[] { "Bratislava" }, StringComparer.Ordinal) },
            { "Slovenya", new(new[] { "Ljubljana" }, StringComparer.Ordinal) },
            { "Hırvatistan", new(new[] { "Zagreb" }, StringComparer.Ordinal) },
            { "Bosna-Hersek", new(new[] { "Saraybosna" }, StringComparer.Ordinal) },
            { "Karadağ", new(new[] { "Podgorica" }, StringComparer.Ordinal) },
            { "Kuzey Makedonya", new(new[] { "Üsküp" }, StringComparer.Ordinal) },
            { "Sırbistan", new(new[] { "Belgrad" }, StringComparer.Ordinal) },
            { "Romanya", new(new[] { "Bükreş" }, StringComparer.Ordinal) },
            { "Litvanya", new(new[] { "Vilnius" }, StringComparer.Ordinal) },
            { "Letonya", new(new[] { "Riga" }, StringComparer.Ordinal) },
            { "Estonya", new(new[] { "Tallinn" }, StringComparer.Ordinal) },
            { "İzlanda", new(new[] { "Reykjavik" }, StringComparer.Ordinal) },
            { "Danimarka", new(new[] { "Kopenhag" }, StringComparer.Ordinal) },
            { "Lüksemburg", new(new[] { "Lüksemburg" }, StringComparer.Ordinal) },
            { "Lihtenştayn", new(new[] { "Vaduz" }, StringComparer.Ordinal) },
            { "Monako", new(new[] { "Monako" }, StringComparer.Ordinal) },
            { "San Marino", new(new[] { "San Marino" }, StringComparer.Ordinal) },
            { "Andorra", new(new[] { "Andorra la Vella" }, StringComparer.Ordinal) },
            { "Mısır", new(new[] { "Kahire" }, StringComparer.Ordinal) },
            { "Tunus", new(new[] { "Tunus" }, StringComparer.Ordinal) },
            { "Cezayir", new(new[] { "Cezayir" }, StringComparer.Ordinal) },
            { "Fas", new(new[] { "Rabat" }, StringComparer.Ordinal) },
            { "Libya", new(new[] { "Trablus" }, StringComparer.Ordinal) },
            { "Sudan", new(new[] { "Hartum" }, StringComparer.Ordinal) },
            { "Nijerya", new(new[] { "Abuja" }, StringComparer.Ordinal) },
            { "Kenya", new(new[] { "Nairobi" }, StringComparer.Ordinal) },
            { "Etiyopya", new(new[] { "Addis Ababa" }, StringComparer.Ordinal) },
            { "Senegal", new(new[] { "Dakar" }, StringComparer.Ordinal) },
            { "Mozambik", new(new[] { "Maputo" }, StringComparer.Ordinal) },
            { "Botsvana", new(new[] { "Gaborone" }, StringComparer.Ordinal) },
            { "Uganda", new(new[] { "Kampala" }, StringComparer.Ordinal) },
            { "Zimbabve", new(new[] { "Harare" }, StringComparer.Ordinal) },
            { "Zambiya", new(new[] { "Lusaka" }, StringComparer.Ordinal) },
            { "Ruanda", new(new[] { "Kigali" }, StringComparer.Ordinal) },
            { "Mali", new(new[] { "Bamako" }, StringComparer.Ordinal) },
            { "Nijer", new(new[] { "Niamey" }, StringComparer.Ordinal) },
            { "Kongo Demokratik Cumhuriyeti", new(new[] { "Kinşasa" }, StringComparer.Ordinal) },
            { "Kongo Cumhuriyeti", new(new[] { "Brazzaville" }, StringComparer.Ordinal) },
            { "Togo", new(new[] { "Lome" }, StringComparer.Ordinal) },
            { "Gana", new(new[] { "Accra" }, StringComparer.Ordinal) },
            { "Sierra Leone", new(new[] { "Freetown" }, StringComparer.Ordinal) },
            { "Gambiya", new(new[] { "Banjul" }, StringComparer.Ordinal) },
            { "Gine", new(new[] { "Conakry" }, StringComparer.Ordinal) },
            { "Gine-Bissau", new(new[] { "Bissau" }, StringComparer.Ordinal) },
            { "Maldivler", new(new[] { "Male" }, StringComparer.Ordinal) },
            { "Nepal", new(new[] { "Katmandu" }, StringComparer.Ordinal) },
            { "Bhutan", new(new[] { "Thimphu" }, StringComparer.Ordinal) },
            { "Pakistan", new(new[] { "İslamabad" }, StringComparer.Ordinal) },
            { "Katar", new(new[] { "Doha" }, StringComparer.Ordinal) },
            { "Kuveyt", new(new[] { "Kuveyt" }, StringComparer.Ordinal) },
            { "Umman", new(new[] { "Maskat" }, StringComparer.Ordinal) },
            { "Suudi Arabistan", new(new[] { "Riyad" }, StringComparer.Ordinal) },
            { "Birleşik Arap Emirlikleri", new(new[] { "Abu Dabi" }, StringComparer.Ordinal) },
            { "Suriye", new(new[] { "Şam" }, StringComparer.Ordinal) },
            { "Ürdün", new(new[] { "Amman" }, StringComparer.Ordinal) },
            { "Filistin", new(new[] { "Ramallah" }, StringComparer.Ordinal) },
            { "İsrail", new(new[] { "Tel Aviv" }, StringComparer.Ordinal) },
            { "İran", new(new[] { "Tahran" }, StringComparer.Ordinal) },
            { "Irak", new(new[] { "Bağdat" }, StringComparer.Ordinal) },
            { "Türkmenistan", new(new[] { "Aşkabat" }, StringComparer.Ordinal) },
            { "Özbekistan", new(new[] { "Taşkent" }, StringComparer.Ordinal) },
            { "Kırgızistan", new(new[] { "Bişkek" }, StringComparer.Ordinal) },
            { "Kazakistan", new(new[] { "Astana" }, StringComparer.Ordinal) },
            { "Moğolistan", new(new[] { "Ulan Batur" }, StringComparer.Ordinal) },
            { "Tayland", new(new[] { "Bangkok" }, StringComparer.Ordinal) },
            { "Vietnam", new(new[] { "Hanoi" }, StringComparer.Ordinal) },
            { "Laos", new(new[] { "Vientiane" }, StringComparer.Ordinal) },
            { "Kamboçya", new(new[] { "Phnom Penh" }, StringComparer.Ordinal) },
            { "Myanmar", new(new[] { "Yangon" }, StringComparer.Ordinal) },
            { "Sri Lanka", new(new[] { "Colombo" }, StringComparer.Ordinal) },
            { "Yeni Zelanda", new(new[] { "Wellington" }, StringComparer.Ordinal) },
            { "Fiji", new(new[] { "Suva" }, StringComparer.Ordinal) },
            { "Vanuatu", new(new[] { "Port Vila" }, StringComparer.Ordinal) },
            { "Samoa", new(new[] { "Apia" }, StringComparer.Ordinal) },
            { "Tonga", new(new[] { "Nuku'alofa" }, StringComparer.Ordinal) },
            { "Papua Yeni Gine", new(new[] { "Port Moresby" }, StringComparer.Ordinal) },
            { "Solomon Adaları", new(new[] { "Honiara" }, StringComparer.Ordinal) },
            { "Tuvalu", new(new[] { "Funafuti" }, StringComparer.Ordinal) },
            { "Marshall Adaları", new(new[] { "Majuro" }, StringComparer.Ordinal) },
            { "Nauru", new(new[] { "Yaren" }, StringComparer.Ordinal) },
            { "Kiribati", new(new[] { "Tarawa" }, StringComparer.Ordinal) },
            { "Bahama Adaları", new(new[] { "Nassau" }, StringComparer.Ordinal) },
            { "Jamaika", new(new[] { "Kingston" }, StringComparer.Ordinal) },
            { "Barbados", new(new[] { "Bridgetown" }, StringComparer.Ordinal) },
            { "Saint Lucia", new(new[] { "Castries" }, StringComparer.Ordinal) },
            { "Saint Kitts ve Nevis", new(new[] { "Basseterre" }, StringComparer.Ordinal) },
            { "Dominika", new(new[] { "Roseau" }, StringComparer.Ordinal) },
            { "Grenada", new(new[] { "Saint George's" }, StringComparer.Ordinal) },
            { "Trinidad ve Tobago", new(new[] { "Port of Spain" }, StringComparer.Ordinal) },
            { "Küba", new(new[] { "Havana" }, StringComparer.Ordinal) },
            { "Panama", new(new[] { "Panama City" }, StringComparer.Ordinal) },
            { "Ekvador", new(new[] { "Quito" }, StringComparer.Ordinal) },
            { "Kolombiya", new(new[] { "Bogota" }, StringComparer.Ordinal) },
            { "Peru", new(new[] { "Lima" }, StringComparer.Ordinal) },
            { "Paraguay", new(new[] { "Asuncion" }, StringComparer.Ordinal) },
            { "Venezuela", new(new[] { "Caracas" }, StringComparer.Ordinal) },
            { "Uruguay", new(new[] { "Montevideo" }, StringComparer.Ordinal) },
            { "Şili", new(new[] { "Santiago" }, StringComparer.Ordinal) },
            { "Bolivya", new(new[] { "La Paz", "Sucre" }, StringComparer.Ordinal) },
            { "Guyana", new(new[] { "Georgetown" }, StringComparer.Ordinal) },
            { "Surinam", new(new[] { "Paramaribo" }, StringComparer.Ordinal) },
            { "Arjantin", new(new[] { "Buenos Aires" }, StringComparer.Ordinal) }
    };

        private static bool CityMatchesCountry(string country, string city) =>
            !string.IsNullOrWhiteSpace(country)
            && !string.IsNullOrWhiteSpace(city)
            && AllowedCitiesByCountry.TryGetValue(country, out var set)
            && set.Contains(city);

        public UpdatePublisherValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Yayıncı adı doldurulmalıdır!!!");
            RuleFor(x => x.EstablishedYear).NotEmpty().WithMessage("Yayıncı kuruluş yılı doldurulmalıdır!!!")
                .InclusiveBetween(DateTime.Now.Year - 200, DateTime.Now.Year).WithMessage("Yayıncı kuruluş yılı geçerli bir yıl olmalıdır!!!");
            RuleFor(x => x.Address).NotEmpty().WithMessage("Adres doldurulmalıdır!!!");
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Telefon numarası doldurulmalıdır!!!")
                .Matches(@"^(?:\+90|0)?5\d{9}$")
                .WithMessage("Telefon numarası geçersiz. Format şu şekilde olmalıdır: +905XXXXXXXXX veya 05XXXXXXXXX");
            RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta doldurulmalıdır!!!")
                .EmailAddress().WithMessage("E-posta formatında doldurulmalıdır!!!");
            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Ülke doldurulmalıdır!!!")
                .Must(country => AllowedCitiesByCountry.ContainsKey(country))
                .WithMessage("Geçersiz ülke.");
            RuleFor(x => x.City)
                .NotEmpty().WithMessage("Şehir doldurulmalıdır!!!")
                .Must((dto, city) => CityMatchesCountry(dto.Country, city))
                .WithMessage(dto =>
                {
                    var allowed = AllowedCitiesByCountry.ContainsKey(dto.Country)
                        ? string.Join(", ", AllowedCitiesByCountry[dto.Country])
                        : "bilinmiyor";
                    return $"Şehir ülke ile eşleşmiyor. '{dto.Country}' için izinli şehirler: {allowed}";
                });
        }
    }
}
