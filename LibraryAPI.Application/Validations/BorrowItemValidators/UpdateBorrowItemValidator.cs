using FluentValidation;
using LibraryAPI.Application.Dtos.BorrowItemDtos;

namespace LibraryAPI.Application.Validations.BorrowItemValidators
{
    public class UpdateBorrowItemValidator : AbstractValidator<UpdateBorrowItemDto>
    {
        public UpdateBorrowItemValidator() {
            RuleFor(x => x.BookId).NotEmpty().WithMessage("Kitabın Benzersiz Numarası boş olamaz!!!")
                .Must(id => id != Guid.Empty).WithMessage("Geçerli bir GUID değeri giriniz!!!");
            RuleFor(x => x.BorrowRecordId).NotEmpty().WithMessage("Ödünç Kayıt Benzersiz Numarası boş olamaz!!!")
                .Must(id => id != Guid.Empty).WithMessage("Geçerli bir GUID değeri giriniz!!!");
        }
    }
}
