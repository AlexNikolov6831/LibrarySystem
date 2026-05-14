using LibrarySystem.Api.DTO.Request;
using LibrarySystem.Application.Commands;
using LibrarySystem.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BooksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var result = await _mediator.Send(new GetAllBooksQuery());
            return Ok(new { Message = "List of books", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(int id)
        {
            var result = await _mediator.Send(new GetBookByIdQuery(id));
            return Ok(new { Message = "Book details", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(CreateBookDto request)
        {
            var result = await _mediator.Send(new CreateBookCommand
            {
                Title = request.Title,
                Author = request.Author,
                Price = request.Price,
                CategoryId = request.CategoryId,
            });
            return Created(string.Empty, new { Message = "Book created successfully", Data = result });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, UpdateBookDto request)
        {
            var result = await _mediator.Send(new UpdateBookCommand
            {
                Id = id,
                Title = request.Title,
                Author = request.Author,
                Price = request.Price,
                CategoryId = request.CategoryId,
            });
            return Ok(new { Message = "Book updated successfully", Data = result });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var result = await _mediator.Send(new DeleteBookCommand(id));
            if (!result)
            {
                return NotFound(new { Message = "Book not found" });
            }
            return Ok(new { Message = "Book deleted successfully" });
        }
    }
}
