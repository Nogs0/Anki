using Anki.Domain.Models.AreasOfStudy;
using Anki.Domain.Repositories.Shared;

namespace Anki.Domain.Repositories
{
    public interface IAreaOfStudyRepository : IRepository<AreaOfStudy, Guid> { }
}
