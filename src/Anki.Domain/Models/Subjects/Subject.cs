using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Anki.Domain.Models.AreasOfStudy;
using Anki.Domain.Models.Shared;

namespace Anki.Domain.Models.Subjects
{
    public class Subject : Entity<long>, ISoftDelete
    {
        public Guid AreaOfStudyId { get; set; }
        public AreaOfStudy? AreaOfStudy { get; set; }

        [MaxLength(256)]
        public required string Name { get; set; }
        public DateTime? LastStudiedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public void SoftDelete()
        {
            DeletedAt = DateTime.UtcNow;
        }

        [SetsRequiredMembers]
        private Subject() { }

        public Subject(AreaOfStudy areaOfStudy, string name)
        {
            ArgumentNullException.ThrowIfNull(areaOfStudy);

            AreaOfStudyId = areaOfStudy.Id;
            AreaOfStudy = areaOfStudy;
            Name = name;
        }
    }
}
