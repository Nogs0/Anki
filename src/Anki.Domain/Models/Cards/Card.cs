using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Anki.Domain.Models.Shared;
using Anki.Domain.Models.Shared.Enums;
using Anki.Domain.Models.Subjects;

namespace Anki.Domain.Models.Cards
{
    public class Card : Entity<long>, ISoftDelete
    {
        public long SubjectId { get; set; }
        public Subject? Subject { get; set; }

        [MaxLength(1024)]
        public required string Question { get; set; }

        [MaxLength(2048)]
        public required string Answer { get; set; }
        public DifficultyLevelEnum DifficultyLevel { get; set; }
        public DateTime? DeletedAt { get; set; }

        public void SoftDelete()
        {
            DeletedAt = DateTime.UtcNow;
        }

        [SetsRequiredMembers]
        private Card() { }

        public Card(
            Subject subject,
            string question,
            string answer,
            DifficultyLevelEnum difficultyLevel
        )
        {
            ArgumentNullException.ThrowIfNull(subject);

            SubjectId = subject.Id;
            Subject = subject;
            Question = question;
            Answer = answer;
            DifficultyLevel = difficultyLevel;
        }
    }
}
