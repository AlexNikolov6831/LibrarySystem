using FluentValidation;
using LibrarySystem.Api.DTO.Request;

namespace LibrarySystem.Api.Validators
{
    public class UpdateLoanValidator : AbstractValidator<UpdateLoanDto>
    {
        public UpdateLoanValidator()
        {
            RuleFor(x => x.MemberId)
                .GreaterThan(0).WithMessage("MemberId must be greater than 0.");
            RuleFor(x => x.LoanItems)
                .NotEmpty().WithMessage("Loan must contain at least one loan item.");

            RuleForEach(x => x.LoanItems).SetValidator(new LoanItemValidator());
        }
    }
}
