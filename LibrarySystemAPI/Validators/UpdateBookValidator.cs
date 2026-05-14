using FluentValidation;
using LibrarySystem.Api.DTO.Request;

namespace LibrarySystem.Api.Validators
{
    public class UpdateBookValidator : AbstractValidator<UpdateBookDto>
    {
        public UpdateBookValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Book title is required.")
                .MaximumLength(200).WithMessage("Book title must not exceed 200 characters.");

            RuleFor(x => x.Author)
                .MaximumLength(500).WithMessage("Author must not exceed 500 characters.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("CategoryId must be greater than 0.");
        }
    }
}
