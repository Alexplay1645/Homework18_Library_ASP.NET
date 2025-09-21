using Homework18_Library_ASP.NET.Application.DTOs;
using Homework18_Library_ASP.NET.Application.Queries.GetBooks;
using Homework18_Library_ASP.NET.Domain.Exceptions;
using Homework18_Library_ASP.NET.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Homework18_Library_ASP.NET.Application.Queries.GetBookById
{
    public class GetBookByIdHandler : IRequestHandler<GetBookByIdQuery, BookDto?>
    {
        private readonly LibraryDbContext _db;
        public GetBookByIdHandler(LibraryDbContext db) => _db = db;

        public async Task<BookDto?> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            var b = await _db.Books.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (b == null) throw new NotFoundException($"Book {request.Id} not found");
            return new BookDto(b.Id, b.Title, b.Author, b.Year, b.IsLocked);
        }
    }
}
