using FluentValidation;
using LibraryAPI.Application.Dtos.AdminOperationDtos;

namespace LibraryAPI.Application.Validations.AdminOperationValidators
{
    public class UpdateAdminOperationValidator : AbstractValidator<UpdateAdminOperationDto>
    {
        private static readonly string[] AllowedActionTypes = { "Create", "Read", "Update", "Delete" };
        public UpdateAdminOperationValidator() {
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
