using Homework18_Library_ASP.NET.Application.DTOs;
using Homework18_Library_ASP.NET.Domain.Entities;
using Homework18_Library_ASP.NET.Infrastructure.Persistence;
using MediatR;

namespace Homework18_Library_ASP.NET.Application.Commands.CreateBook
{
    public class CreateBookHandler : IRequestHandler<CreateBookCommand, BookDto>
    {
        private readonly LibraryDbContext _db;
        public CreateBookHandler(LibraryDbContext db) => _db = db;

        public async Task<BookDto> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var book = new Book
            {
                Title = request.Title,
                Author = request.Author,
                Year = request.Year,
                IsLocked = false
            };

            _db.Books.Add(book);
            await _db.SaveChangesAsync(cancellationToken);

            var history = new BookHistory
            {
                BookId = book.Id,
                Action = "Created",
                By = request.By,
                Snapshot = LibraryDbContext.Snapshot(book)
            };

            _db.BookHistories.Add(history);
            await _db.SaveChangesAsync(cancellationToken);

            return new BookDto(book.Id, book.Title, book.Author, book.Year);
        }
    }
}
