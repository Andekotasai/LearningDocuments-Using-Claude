using eCommerce.Core.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace eCommerce.Core.Validator
{
    public class LoginRequestValidator : AbstractValidator<LoginRequestDTO>
    {
        public LoginRequestValidator()
        {
            RuleFor(log => log.Email).NotEmpty().WithMessage("Email Is Required")
                                    .EmailAddress().WithMessage("Provide Valid Mail");

            RuleFor(log => log.Password).NotEmpty().WithMessage("Password Required");
                                       
                                        //.When(login => Regex.Match(login.Password, "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$"));
           
        }

        
    }
}
