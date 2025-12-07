using Anki.Domain.Models.Cards;
using Anki.Domain.Repositories.Shared;

namespace Anki.Domain.Repositories
{
    public interface ICardRepository : IRepository<Card, long> { }
}