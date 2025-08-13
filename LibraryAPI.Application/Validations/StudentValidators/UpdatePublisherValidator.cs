using FluentValidation;
using LibraryAPI.Application.Dtos.StudentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Validations.StudentValidators
{
    public class UpdateStudentValidator : AbstractValidator<UpdateStudentDto>
    {
        private static readonly string[] departmentNames =
        {
            "Bilgisayar Mühendisliği",
            "Elektrik-Elektronik Mühendisliği",
            "Makine Mühendisliği",
            "İnşaat Mühendisliği",
            "Endüstri Mühendisliği",
            "Mimarlık",
            "İşletme",
            "İktisat",
            "Hukuk",
            "Tıp"
        };
        private static readonly string[] departmentCodes =
        {
            "01", // Bilgisayar Mühendisliği
            "02", // Elektrik-Elektronik Mühendisliği
            "03", // Makine Mühendisliği
            "04", // İnşaat Mühendisliği
            "05", // Endüstri Mühendisliği
            "06", // Mimarlık
            "07", // İşletme
            "08", // İktisat
            "09", // Hukuk
            "10"  // Tıp
        };

        private static string? GetDepartmentCodeByName(string name)
        {
            var idx = Array.IndexOf(departmentNames, name);
            return idx >= 0 ? departmentCodes[idx] : null;
        }

        public UpdateStudentValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Adınızı girmelisiniz!!!")
                .MinimumLength(3).WithMessage("Adınız en az 3 karakter içermeli!!!")
                .MaximumLength(50).WithMessage("Adınız en fazla 50 karakter içermeli!!!");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyadınızı girmelisiniz!!!")
                .MinimumLength(2).WithMessage("Soyadınız en az 2 karaktere içermeli!!!")
                .MaximumLength(30).WithMessage("Soyadınız en fazla 30 karaktere içermeli!!!");
            RuleFor(x => x.Username).NotEmpty().WithMessage("Kullanıcı adınızı girmelisiniz!!!")
                .MinimumLength(5).WithMessage("Kullanıcı adınız en az 5 karakter içermeli")
                .MaximumLength(20).WithMessage("Kullanıcı adınız en fazla 20 karakter içermeli");
            RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta girmelisiniz!!!")
                .EmailAddress().WithMessage("E-posta formatında olmalı!!!");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Şifrenizi girmelisiniz!!!")
                .MinimumLength(8).WithMessage("Şifreniz en az 8 karakterli olmalıdır!!!")
                .MaximumLength(16).WithMessage("Şifreniz en fazla 16 karakterli olmalıdır!!!")
                .Matches(@"[A-Z]").WithMessage("Şifreniz en az 1 tane büyük harf içermelidir!!!")
                .Matches(@"[!@#$%^&*(),.?""{}|<>=_-]").WithMessage("Şifreniz en az bir özel karakter içermelidir!!!");
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Telefon numarası doldurulmalıdır!!!")
                .Matches(@"^(?:\+90|0)?5\d{9}$")
                .WithMessage("Telefon numarası geçersiz. Format şu şekilde olmalıdır: +905XXXXXXXXX veya 05XXXXXXXXX");
            RuleFor(x => x.RegistrationDate)
            .Must(d => d != default)
            .WithMessage("Kayıt tarihi geçerli olmalıdır!!!");

            RuleFor(x => x.Department)
                .NotEmpty().WithMessage("Departman adı doldurulmalıdır!!!")
                .Must(name => GetDepartmentCodeByName(name) != null)
                .WithMessage("Geçersiz departman adı!!!");

            RuleFor(x => x.StudentNumber)
                .NotEmpty().WithMessage("Öğrenci numarası doldurulmalıdır!!!")
                .Matches(@"^\d{10}$").WithMessage("Öğrenci numarası 10 haneli ve sadece rakamlardan oluşmalıdır!!!")
                .Must((dto, sn) =>
                {
                    var yearLast2 = dto.RegistrationDate.Year.ToString("D4").Substring(2, 2);
                    return sn.Substring(0, 2) == yearLast2;
                })
                .WithMessage(dto =>
                {
                    var expected = dto.RegistrationDate.Year.ToString("D4").Substring(2, 2);
                    return $"Öğrenci numarasının ilk 2 hanesi, kayıt yılının son 2 hanesinden oluşmalıdır. Beklenen: {expected}";
                })
                .Must((dto, sn) =>
                {
                    var deptCode = GetDepartmentCodeByName(dto.Department) ?? "";
                    return sn.Substring(2, 2) == deptCode;
                })
                .WithMessage(dto =>
                {
                    var deptCode = GetDepartmentCodeByName(dto.Department) ?? "??";
                    return $"Öğrenci numarasının 3. ve 4. haneleri bölüm kodu olmalıdır. Beklenen: {deptCode}.";
                });

        }
    }
}
