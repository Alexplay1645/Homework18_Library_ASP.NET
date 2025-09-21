using MediatR;

namespace Homework18_Library_ASP.NET.Application.Commands.DeleteBook
{
    public record DeleteBookCommand(Guid Id, string? By) : IRequest<Unit>;
}
