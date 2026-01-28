using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.User
{
    public class ResetPasswordRequestDto
    {
  
        public string Email { get; set; } = default!;

        public string Token { get; set; } = default!;

     
        public string NewPassword { get; set; } = default!;
    }
    public class ResetPasswordRequestDtoValidation : AbstractValidator<ResetPasswordRequestDto>
    {
        public ResetPasswordRequestDtoValidation()
        {


            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Email cannot be empty and must be valid.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("The password cannot be empty!")
                .Must(r =>
                {
                    Regex passwordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,50}$");
                    return passwordRegex.IsMatch(r);
                }).WithMessage("Password format is not correct!")
                .Must(p => !p.Contains(" ")).WithMessage("The password cannot contain spaces!");

        }
    }
}
