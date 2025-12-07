using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Anki.Domain.Models.Shared;

namespace Anki.Domain.Models.AreasOfStudy
{
    public class AreaOfStudy : Entity<Guid>, ISoftDelete
    {
        [MaxLength(256)]
        public required string Name { get; set; }
        public DateTime? LastStudiedAt { get; private set; }
        public bool IsActive { get; private set; } = true;
        public DateTime? DeletedAt { get; set; }

        [SetsRequiredMembers]
        private AreaOfStudy() { }

        public AreaOfStudy(string name)
        {
            Name = name;
        }

        public void SoftDelete()
        {
            DeletedAt = DateTime.UtcNow;
        }
    }
}
