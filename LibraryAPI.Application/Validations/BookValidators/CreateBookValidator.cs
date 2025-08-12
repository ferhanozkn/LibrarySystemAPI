using FluentValidation;
using LibraryAPI.Application.Dtos.BookDtos;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Validations.BookValidators
{
    public class CreateBookValidator : AbstractValidator<CreateBookDto>
    {
        public CreateBookValidator() {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Kitabın başlığı doldurulmalıdır!!!")
                .MinimumLength(2).WithMessage("Kitabın başlığı 2 karakterden az olmamalıdır!!!")
                .MaximumLength(50).WithMessage("Kitabın başlığı 50 karakteri aşmamalıdır!!!");
            RuleFor(x => x.ISBN).NotEmpty().WithMessage("ISBN numarası boş olmamalıdır!!!")
                .Matches(@"^(?:\d{9}[\dX]|\d{13})$").WithMessage("ISBN numarası geçerli bir formatta olmalıdır!!!");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Kitap açıklaması boş olamaz!!!")
                .MinimumLength(10).WithMessage("Kitap açıklaması minimum 10 karakter içermeli!!!")
                .MaximumLength(100).WithMessage("Kitap açıklaması maksimum 100 karakter içermeli!!!");
            RuleFor(x => x.PublishedYear).NotEmpty().WithMessage("Kitabın yayınlanma yılı doldurulmalıdır!!!")
                .InclusiveBetween(DateTime.Now.Year - 200, DateTime.Now.Year).WithMessage("Kitabın yayınlanma yılı geçerli bir yıl olmalıdır!!!");
        }
    }
}
