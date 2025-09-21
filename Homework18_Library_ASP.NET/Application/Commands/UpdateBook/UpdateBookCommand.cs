using MediatR;

namespace Homework18_Library_ASP.NET.Application.Commands.UpdateBook
{
    public record UpdateBookCommand(Guid Id, string Title, string? Author, int? Year, string? By) : IRequest<Unit>;
}
