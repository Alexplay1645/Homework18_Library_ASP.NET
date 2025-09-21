
namespace Homework18_Library_ASP.NET.Application.DTOs
{
    public class BookDto
    {
        private Guid id;
        private string title;
        private string? author;
        private int? year;
        private bool isLocked;

        public BookDto(Guid id, string title, string? author, int? year)
        {
            this.id = id;
            this.title = title;
            this.author = author;
            this.year = year;
        }

        public BookDto(Guid id, string title, string? author, int? year, bool isLocked)
        {
            this.id = id;
            this.title = title;
            this.author = author;
            this.year = year;
            this.isLocked = isLocked;
        }

        public object Id { get; internal set; }
    }
}
