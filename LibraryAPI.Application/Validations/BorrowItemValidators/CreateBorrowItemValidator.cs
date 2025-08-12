using FluentValidation;
using LibraryAPI.Application.Dtos.BorrowItemDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Validations.BorrowItemValidators
{
    public class CreateBorrowItemValidator : AbstractValidator<CreateBorrowItemDto>
    {
        public CreateBorrowItemValidator() {
            RuleFor(x => x.BookId).NotEmpty().WithMessage("Kitabın Benzersiz Numarası boş olamaz!!!")
                .Must(id => id != Guid.Empty).WithMessage("Geçerli bir GUID değeri giriniz!!!");
            RuleFor(x => x.BorrowRecordId).NotEmpty().WithMessage("Ödünç Kayıt Benzersiz Numarası boş olamaz!!!")
                .Must(id => id != Guid.Empty).WithMessage("Geçerli bir GUID değeri giriniz!!!");
        }
    }
}
