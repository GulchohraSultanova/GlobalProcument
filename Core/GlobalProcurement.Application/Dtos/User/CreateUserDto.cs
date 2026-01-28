using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.User
{
    public class CreateUserDto
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }

    }
    public class CreateUserDtoValidation : AbstractValidator<CreateUserDto>
    {
        public CreateUserDtoValidation()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name cannot be empty.");

            RuleFor(x => x.Surname).NotEmpty().WithMessage("Surname cannot be empty.");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Email cannot be empty and must be valid.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("The password cannot be empty!")
                .Must(r =>
                {
                    Regex passwordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,50}$");
                    return passwordRegex.IsMatch(r);
                }).WithMessage("Password format is not correct!")
                .Must(p => !p.Contains(" ")).WithMessage("The password cannot contain spaces!");

            RuleFor(x => x.PhoneNumber)
           .NotEmpty().WithMessage("Telefon nömrəsi boş ola bilməz.")
           .Matches(@"^(\+994|0)(50|51|55|70|77|10|99|12|60)\d{7}$")
           .WithMessage("Telefon nömrəsi düzgün formatda olmalıdır (məs: 0501234567 və ya +994501234567).");
        }
    }
}
