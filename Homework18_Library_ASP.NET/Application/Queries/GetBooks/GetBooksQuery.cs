using Homework18_Library_ASP.NET.Application.DTOs;
using MediatR;

namespace Homework18_Library_ASP.NET.Application.Queries.GetBooks
{
    public record GetBooksQuery(string? Title, string? Author, int? Year) : IRequest<IEnumerable<BookDto>>;
}
