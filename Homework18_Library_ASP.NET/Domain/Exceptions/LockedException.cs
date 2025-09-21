namespace Homework18_Library_ASP.NET.Domain.Exceptions
{
    public class LockedException : Exception
    {
        public LockedException(string message) : base(message) { }
    }
}
