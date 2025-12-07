using Anki.Domain.Models.AreasOfStudy;
using Anki.Domain.Repositories;
using Anki.Domain.Repositories.Shared;
using Anki.Infrastructure.Persistence.Repositories.Shared;

namespace Anki.Infrastructure.Persistence.Repositories
{
    public class AreaOfStudyRepository : Repository<AreaOfStudy, Guid>, IAreaOfStudyRepository
    {
        public AreaOfStudyRepository(AppDbContext context)
            : base(context) { }
    }
}
