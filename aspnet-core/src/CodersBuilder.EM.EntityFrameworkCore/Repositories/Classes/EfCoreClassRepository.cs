using CodersBuilder.EM.Classes;
using CodersBuilder.EM.EntityFrameworkCore;
using CodersBuilder.EM.Groups;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CodersBuilder.EM.Repositories.Classes
{
    public class EfCoreClassRepository : EfCoreRepository<EMDbContext, Class, Guid>, IClassRepository
    {
        public EfCoreClassRepository(IDbContextProvider<EMDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<ClassWithDetails>> GetListAsync(
            string sorting,
            int skipCount,
            int maxResultCount,
            CancellationToken cancellationToken = default
        )
        {
            var query = await ApplyFilterAsync();

            return await query
                .OrderBy<ClassWithDetails, object>(x => !string.IsNullOrWhiteSpace(sorting) ? sorting : nameof(Class.Name))
                .PageBy(skipCount, maxResultCount)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<ClassWithDetails> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var query = await ApplyFilterAsync();

            return await query
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
        }

        private async Task<IQueryable<ClassWithDetails>> ApplyFilterAsync()
        {
            var dbContext = await GetDbContextAsync();

            return (await GetDbSetAsync()).Include(x => x.Groups)
                .Select(x => new ClassWithDetails 
                { 
                    Id = x.Id, 
                    Name = x.Name,
                    CreationTime = x.CreationTime,
                    GroupNames = (from classGroup in x.Groups join g in dbContext.Set<Group>() on classGroup.GroupId equals g.Id select g.Name).ToArray()
                });
        }

        public override Task<IQueryable<Class>> WithDetailsAsync() 
        { 
            return base.WithDetailsAsync(x => x.Groups); 
        }
    }
}
