namespace Anki.Domain.Models.Shared
{
    public interface ISoftDelete
    {
        DateTime? DeletedAt { get; protected set; }
        void SoftDelete();
    }
}
