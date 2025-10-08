using eCommerce.Core.DTO;
using FluentValidation;

namespace eCommerce.Core.Validators;

public class RegisterRequestValidation : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidation()
    {
        RuleFor(x => x.PersonName).NotEmpty().WithMessage("Person Name is required")
            .Length(3, 50).WithMessage("Person Name should be 3 to 50 character long");

        RuleFor(e => e.Email).NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email address format");

        RuleFor(p => p.Password).NotEmpty().WithMessage("Password is required")
            .Length(8, 50).WithMessage("Password be 8 to 50 character long");
           
        RuleFor(g => g.Gender).IsInEnum().WithMessage("Invalid gender option");
    }
}
