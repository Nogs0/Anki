using System.Linq.Expressions;
using Anki.Domain.Models.AreasOfStudy;
using Anki.Domain.Models.Cards;
using Anki.Domain.Models.Shared;
using Anki.Domain.Models.Subjects;
using Microsoft.EntityFrameworkCore;

namespace Anki.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<AreaOfStudy> AreaOfStudies { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Card> Cards { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                Expression? filter = null;

                if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
                {
                    var softDeleteFilter = Expression.Equal(
                        Expression.Property(
                            Expression.Convert(parameter, typeof(ISoftDelete)),
                            "DeletedAt"
                        ),
                        Expression.Constant(null)
                    );

                    if (filter == null)
                        filter = softDeleteFilter;
                    else
                        filter = Expression.AndAlso(filter, softDeleteFilter);
                }
            }
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetDeletedAtOnISoftDeleteEntities();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void SetDeletedAtOnISoftDeleteEntities()
        {
            var deletedEntries = ChangeTracker
                .Entries()
                .Where(e => e.State == EntityState.Deleted && e.Entity is ISoftDelete)
                .ToList();

            foreach (var entry in deletedEntries)
            {
                var softDeleteEntity = (ISoftDelete)entry.Entity;
                softDeleteEntity.SoftDelete();
                entry.State = EntityState.Modified;
            }
        }
    }
}
