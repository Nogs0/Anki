namespace Anki.Domain.Models.Shared
{
    public class Entity<TPrimaryKey>
    {
        public required TPrimaryKey Id { get; set; }
    }
}
