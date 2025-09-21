using Homework18_Library_ASP.NET.Application.Commands.CreateBook;
using Homework18_Library_ASP.NET.Application.Commands.DeleteBook;
using Homework18_Library_ASP.NET.Application.Commands.UpdateBook;
using Homework18_Library_ASP.NET.Application.Queries.GetBooks;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Homework18_Library_ASP.NET.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BooksController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? title, [FromQuery] string? author, [FromQuery] int? year)
        {
            var result = await _mediator.Send(new GetBooksQuery(title, author, year));
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var res = await _mediator.Send(new GetBookByIdQuery(id));
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookCommand cmd)
        {
            var created = await _mediator.Send(cmd);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBookRequest req)
        {
            var cmd = new UpdateBookCommand(id, req.Title, req.Author, req.Year, req.EditedBy);
            var updated = await _mediator.Send(cmd);
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, [FromQuery] string? by)
        {
            await _mediator.Send(new DeleteBookCommand(id, by));
            return NoContent();
        }

        public class UpdateBookRequest
        {
            public string? Title { get; set; }
            public string? Author { get; set; }
            public int? Year { get; set; }
            public string? EditedBy { get; set; }
        }
    }
}
