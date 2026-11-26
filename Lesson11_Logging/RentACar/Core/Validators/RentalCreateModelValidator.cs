using Core.CreateModels;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Validators
{
    public class RentalCreateModelValidator
       : AbstractValidator<RentalCreateModel>
    {
        public RentalCreateModelValidator()
        {
            // תאריך סיום אחרי תאריך התחלה
            RuleFor(x => x.RentalEndDate)
                .GreaterThan(x => x.RentalStartDate)
                .WithMessage("Rental end date must be after start date.");

            // תאריך התחלה לא בעבר
            RuleFor(x => x.RentalStartDate)
                .Must(date => date >= DateTime.Today)
                .WithMessage("Rental start date cannot be in the past.");

            // מינימום יום השכרה (אופציונלי לדוגמה)
            RuleFor(x => x)
                .Must(x => (x.RentalEndDate - x.RentalStartDate).Days >= 1)
                .WithMessage("Minimum rental period is 1 day.");
        }
    }
}
