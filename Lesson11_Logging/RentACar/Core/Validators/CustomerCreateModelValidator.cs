using Core.CreateModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace Core.Validators
{
    public class CustomerCreateModelValidator : AbstractValidator<CustomerCreateModel>
    {
        public CustomerCreateModelValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .Length(5, 20);

            RuleFor(x => x.FirstName)
                .NotEmpty();

            RuleFor(x => x.LastName)
                .NotEmpty();

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Phone)
                .NotEmpty()
                .Matches(@"^[0-9]{10,15}$");

            RuleFor(x => x.LicenseNumber)
                .NotEmpty();

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(6);
        }
    }
}
