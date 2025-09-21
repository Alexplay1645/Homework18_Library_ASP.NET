using Homework18_Library_ASP.NET.Application.DTOs;
using Homework18_Library_ASP.NET.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Homework18_Library_ASP.NET.Application.Queries.GetBooks
{
    public class GetBooksHandler : IRequestHandler<GetBooksQuery, IEnumerable<BookDto>>
    {
        private readonly LibraryDbContext _db;
        public GetBooksHandler(LibraryDbContext db) => _db = db;

        public async Task<IEnumerable<BookDto>> Handle(GetBooksQuery request, CancellationToken cancellationToken)
        {
            var q = _db.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Title))
                q = q.Where(b => b.Title.Contains(request.Title));

            if (!string.IsNullOrWhiteSpace(request.Author))
                q = q.Where(b => b.Author != null && b.Author.Contains(request.Author));

            if (request.Year.HasValue)
                q = q.Where(b => b.Year == request.Year.Value);

            return await q
                .Select(b => new BookDto(b.Id, b.Title, b.Author, b.Year, b.IsLocked))
                .ToListAsync(cancellationToken);
        }
    }
}
