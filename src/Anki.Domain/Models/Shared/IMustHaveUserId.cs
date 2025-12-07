using System.ComponentModel.DataAnnotations;

namespace Anki.Domain.Models.Shared
{
    public interface IMustHaveUserId
    {
        long UserId { get; protected set; }
    }
}
