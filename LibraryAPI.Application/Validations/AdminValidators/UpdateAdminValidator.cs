using FluentValidation;
using LibraryAPI.Application.Dtos.AdminDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Validations.AdminValidators
{
    public class UpdateAdminValidator : AbstractValidator<UpdateAdminDto>
    {
        public UpdateAdminValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Adınızı girmelisiniz!!!")
                .MinimumLength(3).WithMessage("Adınız en az 3 karakter içermeli!!!")
                .MaximumLength(50).WithMessage("Adınız en fazla 50 karakter içermeli!!!");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyadınızı girmelisiniz!!!")
                .MinimumLength(2).WithMessage("Soyadınız en az 2 karaktere içermeli!!!")
                .MaximumLength(30).WithMessage("Soyadınız en fazla 30 karaktere içermeli!!!");
            RuleFor(x => x.Username).NotEmpty().WithMessage("Kullanıcı adınızı girmelisiniz!!!")
                .MinimumLength(5).WithMessage("Kullanıcı adınız en az 5 karakter içermeli")
                .MaximumLength(20).WithMessage("Kullanıcı adınız en az 20 karakter içermeli");
            RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta girmelisiniz!!!")
                .EmailAddress().WithMessage("E-posta formatında olmalı!!!");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Şifrenizi girmelisiniz!!!")
                .MinimumLength(8).WithMessage("Şifreniz en az 8 karakterli olmalıdır!!!")
                .MaximumLength(16).WithMessage("Şifreniz en az 16 karakterli olmalıdır!!!")
                .Matches(@"[A-Z}").WithMessage("Şifreniz en az 1 tane büyük harf içermelidir!!!")
                .Matches(@"[!@#$%^&*(),.?""{}|<>]").WithMessage("Şifreniz en az bir özel karakter içermelidir!!!");
        }
    }
}
