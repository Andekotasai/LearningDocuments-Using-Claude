using eCommerce.Core.DTO;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Validator
{
    public class RegisterRequestValidator:AbstractValidator<RegisterRequestDTO>
    {
        public RegisterRequestValidator()
        {
            RuleFor(req => req.Email)
                .NotEmpty().WithMessage("Email Should Not Empty")
                 .EmailAddress().WithMessage("Provide Proper Email");

            RuleFor(req => req.PersonName)
                .NotEmpty().WithMessage("Person Name Should Not Empty")
                 .Length(1, 50).WithMessage("Should be between 1 and 50 characters long");

            RuleFor(req => req.password)
                .NotEmpty().WithMessage("Password Should Not Empty")
                .Matches("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$").WithMessage("Please Provide Valid Password");

            RuleFor(req => req.Gender)
                .IsInEnum().WithMessage("Select Valid Gender");
            


        }
    }
}
