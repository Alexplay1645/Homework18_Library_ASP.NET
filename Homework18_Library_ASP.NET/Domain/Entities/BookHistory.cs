using System.ComponentModel.DataAnnotations;

namespace Homework18_Library_ASP.NET.Domain.Entities
{
    public class BookHistory
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid BookId { get; set; }

        public string Action { get; set; } = null!;

        public string? By { get; set; }

        public DateTime When { get; set; } = DateTime.UtcNow;

        public string Snapshot { get; set; } = null!;
    }
}
