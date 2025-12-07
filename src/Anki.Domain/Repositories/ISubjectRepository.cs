using Anki.Domain.Models.Subjects;
using Anki.Domain.Repositories.Shared;

namespace Anki.Domain.Repositories
{
    public interface ISubjectRepository : IRepository<Subject, long> { }
}
