using System.ComponentModel.DataAnnotations;

namespace Homework18_Library_ASP.NET.Domain.Entities
{
    public class Book
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Title { get; set; } = null!;

        public string? Author { get; set; }

        public int? Year { get; set; }

        public bool IsLocked { get; set; } = false;
        public string? LockedBy { get; set; }
        public DateTime? LockTime { get; set; }
    }
}
