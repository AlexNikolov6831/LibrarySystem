using FluentValidation;
using FluentValidation.Results;
using LibrarySystem.Api.DTO.Request;
using LibrarySystem.Application.Commands;
using LibrarySystem.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IValidator<CreateLoanDto> _createValidator;
        public LoansController(IMediator mediator, IValidator<CreateLoanDto> createValidator)
        {
            _mediator = mediator;
            _createValidator = createValidator;
        }

        [HttpGet]
        public async Task<IActionResult> GetLoans()
        {
            var result = await _mediator.Send(new GetAllLoansQuery());
            return Ok(new { Message = "List of loans", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLoanById(int id)
        {
            var result = await _mediator.Send(new GetLoanByIdQuery(id));
            return Ok(new { Message = "Loan details", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> CreateLoan(CreateLoanDto request)
        {
            ValidationResult validationResult = await _createValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return BadRequest(new { Message = "Validation failed", Errors = validationResult.Errors.Select(e => e.ErrorMessage) });
            }

            var result = await _mediator.Send(new CreateLoanCommand
            {
                MemberId = request.MemberId,
                LoanItems = request.LoanItems,
            });
            return Created(string.Empty, new { Message = "Loan created successfully", Data = result });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLoan(int id, UpdateLoanDto request)
        {
            var result = await _mediator.Send(new UpdateLoanCommand
            {
                Id = id,
                MemberId = request.MemberId,
                LoanItems = request.LoanItems,
            });
            return Ok(new { Message = "Loan updated successfully", Data = result });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLoan(int id)
        {
            var result = await _mediator.Send(new DeleteLoanCommand(id));
            if (!result)
            {
                return NotFound(new { Message = "Loan not found" });
            }
            return Ok(new { Message = "Loan deleted successfully" });
        }
    }
}
