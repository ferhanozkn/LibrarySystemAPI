using FluentValidation;
using LibraryAPI.Application.Dtos.BorrowRecordDtos;

namespace LibraryAPI.Application.Validations.BorrowRecordValidators
{
    public class UpdateBorrowRecordValidator : AbstractValidator<UpdateBorrowRecordDto>
    {
        private static readonly string[] StatusArray = { "Borrowed", "Returned", "Overdue" };
        public UpdateBorrowRecordValidator() {
            RuleFor(x => x.Status).NotEmpty().WithMessage("Statü boş geçilmemelidir!!!")
                .Must(value => StatusArray.Contains(value.ToLower()))
                .WithMessage("Statü şu formatlardan bir tanesi gibi doldurulmalıdır : Borrowed, Returned, Overdue");
            RuleFor(x => x.StudentId).NotEmpty().WithMessage("Öğrenci Benzersiz Numarası boş olamaz!!!")
                .Must(id => id != Guid.Empty).WithMessage("Geçerli bir GUID değeri giriniz!!!");
        }
    }
}
