using Homework18_Library_ASP.NET.Domain.Entities;
using Homework18_Library_ASP.NET.Domain.Exceptions;
using Homework18_Library_ASP.NET.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Homework18_Library_ASP.NET.Application.Commands.DeleteBook
{
    public class DeleteBookHandler : IRequestHandler<DeleteBookCommand, Unit>
    {
        private readonly LibraryDbContext _db;
        public DeleteBookHandler(LibraryDbContext db) => _db = db;

        public async Task<Unit> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
            if (book == null) throw new NotFoundException($"Book {request.Id} not found");

            if (book.IsLocked)
                throw new LockedException($"Book {request.Id} is locked and cannot be deleted");

            _db.Books.Remove(book);
            await _db.SaveChangesAsync(cancellationToken);

            var hist = new BookHistory
            {
                BookId = request.Id,
                Action = "Deleted",
                By = request.By,
                Snapshot = LibraryDbContext.Snapshot(book)
            };
            _db.BookHistories.Add(hist);
            await _db.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
