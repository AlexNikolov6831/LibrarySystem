using FluentValidation;
using LibrarySystem.Api.DTO.Request;

namespace LibrarySystem.Api.Validators
{
    public class CreateMemberValidator : AbstractValidator<CreateMemberDto>
    {
        public CreateMemberValidator()
        {
            RuleFor(x => x.MaxBooksAllowed)
                .GreaterThan(0).WithMessage("Max books allowed must be greater than 0.")
                .LessThanOrEqualTo(20).WithMessage("Max books allowed must not exceed 20.");
        }
    }
}
