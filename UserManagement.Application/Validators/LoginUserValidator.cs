using FluentValidation;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.Validators
{
    public class LoginUserValidator : AbstractValidator<LoginDto>
    {
        public LoginUserValidator() 
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Username is Required!");
                

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is Required!");

        }


    }
}
