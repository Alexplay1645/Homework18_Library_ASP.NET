using Homework18_Library_ASP.NET.Application.DTOs;
using MediatR;

namespace Homework18_Library_ASP.NET.Application.Commands.CreateBook
{
    public record CreateBookCommand(string Title, string? Author, int? Year, string? By) : IRequest<BookDto>;
}
