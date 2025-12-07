using Anki.Domain.Models.Cards;
using Anki.Domain.Repositories;
using Anki.Infrastructure.Persistence.Repositories.Shared;
using Microsoft.EntityFrameworkCore;

namespace Anki.Infrastructure.Persistence.Repositories
{
    public class CardRepository : Repository<Card, long>, ICardRepository
    {
        public CardRepository(AppDbContext context)
            : base(context) { }

        public async Task<List<Card>> GetAllCardsBySubjectId(long subjectId)
        {
            return await _entities.Where(e => e.SubjectId == subjectId).ToListAsync();
        }
    }
}
