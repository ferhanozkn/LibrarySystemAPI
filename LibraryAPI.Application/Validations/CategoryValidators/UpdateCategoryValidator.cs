using FluentValidation;
using LibraryAPI.Application.Dtos.CategoryDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Validations.CategoryValidators
{
    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryValidator() {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Kategori ismi doldurulmalıdır!!!");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Kategori açıklaması doldurulmalıdır!!!");
        }
    }
}
