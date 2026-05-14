using FluentValidation;
using LibrarySystem.Application.Models.Loan;

namespace LibrarySystem.Api.Validators
{
    public class LoanItemValidator : AbstractValidator<LoanItemRequestModel>
    {
        public LoanItemValidator()
        {
            RuleFor(x => x.BookId)
                .GreaterThan(0).WithMessage("BookId must be greater than 0.");
            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
        }
    }
}
