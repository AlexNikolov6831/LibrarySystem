using FluentValidation;
using LibrarySystem.Api.DTO.Request;

namespace LibrarySystem.Api.Validators
{
    public class CreateFineValidator : AbstractValidator<CreateFineDto>
    {
        public CreateFineValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Fine amount must be greater than 0.");

            RuleFor(x => x.PaymentMethod)
                .IsInEnum().WithMessage("Invalid payment method.");

            RuleFor(x => x.MemberId)
                .GreaterThan(0).WithMessage("MemberId must be greater than 0.");
        }
    }
}
