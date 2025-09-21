using Homework18_Library_ASP.NET.Domain.Entities;
using Homework18_Library_ASP.NET.Domain.Exceptions;
using Homework18_Library_ASP.NET.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Homework18_Library_ASP.NET.Application.Commands.UpdateBook
{
    public class UpdateBookHandler : IRequestHandler<UpdateBookCommand, Unit>
    {
        private readonly LibraryDbContext _db;
        public UpdateBookHandler(LibraryDbContext db) => _db = db;

        public async Task<Unit> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
            if (book == null) throw new NotFoundException($"Book {request.Id} not found");

            if (book.IsLocked)
                throw new LockedException($"Book {request.Id} is locked and cannot be updated");

            book.IsLocked = true;
            await _db.SaveChangesAsync(cancellationToken);

            book.Title = request.Title;
            book.Author = request.Author;
            book.Year = request.Year;

            book.IsLocked = false;

            await _db.SaveChangesAsync(cancellationToken);

            var history = new BookHistory
            {
                BookId = request.Id,
                Action = "Updated",
                By = request.By,
                Snapshot = LibraryDbContext.Snapshot(book)
            };
            _db.BookHistories.Add(history);
            await _db.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
