using FluentValidation;
using LibraryAPI.Application.Dtos.AdminDtos;
using LibraryAPI.Application.Dtos.AdminOperationDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Validations.AdminOperationValidators
{
    public class CreateAdminOperationValidator : AbstractValidator<CreateAdminOperationDto>
    {
        private static readonly string[] AllowedActionTypes = { "Create", "Read", "Update", "Delete" };
        public CreateAdminOperationValidator()
        {
            RuleFor(x => x.TargetTable).NotEmpty().WithMessage("Hedef tablo boş olamaz!!!")
                .MinimumLength(3).WithMessage("Hedef tablosu minimum 3 karakter içermeli!!!")
                .MaximumLength(50).WithMessage("Hedef tablosu maksimum 50 karakter içermeli!!!");
            RuleFor(x => x.ActionType).NotEmpty().Must(value => AllowedActionTypes.Contains(value.ToLower()))
            .WithMessage("Sadece CRUD (Create,Read,Update ve Delete) işlemlerine izin verilir.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama boş olamaz!!!")
                .MinimumLength(10).WithMessage("Açıklama minimum 10 karakter içermeli!!!")
                .MaximumLength(100).WithMessage("Açıklama maksimum 100 karakter içermeli!!!");
        }
    }
}
