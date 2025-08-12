using FluentValidation;
using LibraryAPI.Application.Dtos.AdminDtos;
using LibraryAPI.Application.Dtos.AuthorDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Validations.AuthorValidators
{
    public class UpdateAuthorValidator : AbstractValidator<UpdateAuthorDto>
    {
        public UpdateAuthorValidator() {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Adınızı girmelisiniz!!!")
                .MinimumLength(3).WithMessage("Adınız en az 3 karakter içermeli!!!")
                .MaximumLength(50).WithMessage("Adınız en fazla 50 karakter içermeli!!!");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyadınızı girmelisiniz!!!")
                .MinimumLength(2).WithMessage("Soyadınız en az 2 karaktere içermeli!!!")
                .MaximumLength(30).WithMessage("Soyadınız en fazla 30 karaktere içermeli!!!");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama boş olamaz!!!")
                .MinimumLength(10).WithMessage("Açıklama minimum 10 karakter içermeli!!!")
                .MaximumLength(100).WithMessage("Açıklama maksimum 100 karakter içermeli!!!");
        }
    }
}
