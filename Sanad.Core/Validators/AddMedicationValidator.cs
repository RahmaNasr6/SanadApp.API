using FluentValidation;
using Sanad.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.Validators
{
    public class AddMedicationValidator : AbstractValidator<AddMedicineDto>
    {
        public AddMedicationValidator()
        {
            RuleFor(x => x.MedicineName)
                .NotEmpty().WithMessage("اسم الدواء مطلوب")
                .MaximumLength(200).WithMessage("اسم الدواء لا يتجاوز 200 حرف");

            RuleFor(x => x.Time)
                .NotEmpty().WithMessage("وقت الدواء مطلوب");

            RuleFor(x => x.Days)
                .NotEmpty().WithMessage("يوم الدواء مطلوب");
        }
    }
}
