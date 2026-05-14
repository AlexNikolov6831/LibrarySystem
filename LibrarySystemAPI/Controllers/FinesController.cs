using LibrarySystem.Api.DTO.Request;
using LibrarySystem.Application.Commands;
using LibrarySystem.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class FinesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public FinesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetFines()
        {
            var result = await _mediator.Send(new GetAllFinesQuery());
            return Ok(new { Message = "List of fines", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFineById(int id)
        {
            var result = await _mediator.Send(new GetFineByIdQuery(id));
            return Ok(new { Message = "Fine details", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> CreateFine(CreateFineDto request)
        {
            var result = await _mediator.Send(new CreateFineCommand
            {
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod,
                MemberId = request.MemberId,
            });
            return Created(string.Empty, new { Message = "Fine created successfully", Data = result });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFine(int id, UpdateFineDto request)
        {
            var result = await _mediator.Send(new UpdateFineCommand
            {
                Id = id,
                Amount = request.Amount,
                IsSuccessful = request.IsSuccessful,
                PaymentMethod = request.PaymentMethod,
                MemberId = request.MemberId,
            });
            return Ok(new { Message = "Fine updated successfully", Data = result });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFine(int id)
        {
            var result = await _mediator.Send(new DeleteFineCommand(id));
            if (!result)
            {
                return NotFound(new { Message = "Fine not found" });
            }
            return Ok(new { Message = "Fine deleted successfully" });
        }
    }
}
