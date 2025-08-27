using FluentValidation;
using LibraryAPI.Application.Dtos.ImageDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Validations.ImageValidators
{
    public class CreateImageValidator : AbstractValidator<CreateImageDto>
    {
        public CreateImageValidator() { 
            
        }
    }
}
