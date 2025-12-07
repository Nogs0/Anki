using Anki.Domain.Models.Subjects;
using Anki.Domain.Repositories;
using Anki.Infrastructure.Persistence.Repositories.Shared;
using Microsoft.EntityFrameworkCore;

namespace Anki.Infrastructure.Persistence.Repositories
{
    public class SubjectRepository : Repository<Subject, long>, ISubjectRepository
    {
        public SubjectRepository(AppDbContext context)
            : base(context) { }

        public async Task<List<Subject>> GetAllSubjectsByAreaOfStudyId(Guid areaOfStudyId)
        {
            return await _entities.Where(e => e.AreaOfStudyId == areaOfStudyId).ToListAsync();
        }
    }
}
