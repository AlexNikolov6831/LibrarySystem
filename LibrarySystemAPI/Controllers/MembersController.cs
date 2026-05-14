using LibrarySystem.Api.DTO.Request;
using LibrarySystem.Application.Commands;
using LibrarySystem.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public MembersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetMembers()
        {
            var result = await _mediator.Send(new GetAllMembersQuery());
            return Ok(new { Message = "List of members", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMemberById(int id)
        {
            var result = await _mediator.Send(new GetMemberByIdQuery(id));
            return Ok(new { Message = "Member details", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberDto request)
        {
            var result = await _mediator.Send(new CreateMemberCommand
            {
                MaxBooksAllowed = request.MaxBooksAllowed,
                IsActive = request.IsActive,
                Enabled = request.Enabled,
            });
            return Created(string.Empty, new { Message = "Member created successfully", Data = result });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMember(int id, UpdateMemberDto request)
        {
            var result = await _mediator.Send(new UpdateMemberCommand
            {
                Id = id,
                MaxBooksAllowed = request.MaxBooksAllowed,
                IsActive = request.IsActive,
                Enabled = request.Enabled,
            });
            return Ok(new { Message = "Member updated successfully", Data = result });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var result = await _mediator.Send(new DeleteMemberCommand(id));
            if (!result)
            {
                return NotFound(new { Message = "Member not found" });
            }
            return Ok(new { Message = "Member deleted successfully" });
        }
    }
}
