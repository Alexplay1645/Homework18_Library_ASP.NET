using System.Text.Json;
using Homework18_Library_ASP.NET.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Homework18_Library_ASP.NET.Infrastructure.Persistence
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> opts) : base(opts) { }

        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<BookHistory> BookHistories { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public static string Snapshot(Book book)
        {
            return JsonSerializer.Serialize(new
            {
                book.Id,
                book.Title,
                book.Author,
                book.Year,
                book.IsLocked,
                book.LockedBy,
                book.LockTime
            });
        }
    }
}
