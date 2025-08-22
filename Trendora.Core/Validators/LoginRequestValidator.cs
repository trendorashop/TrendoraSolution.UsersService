using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trendora.Core.DTO;

namespace Trendora.Core.Validators
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(temp => temp.Email).NotEmpty().WithMessage("Email is required").EmailAddress()
                .WithMessage("Invalid email address");

            //Password
            RuleFor(temp => temp.Password)
                .NotEmpty().WithMessage("Password is required");

        }
    }
}
