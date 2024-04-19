using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace CodersBuilder.EM.Classes
{
    public interface IClassRepository : IRepository<Class, Guid>
    {
        Task<List<ClassWithDetails>> GetListAsync(
            string sorting,
            int skipCount,
            int maxResultCount,
            CancellationToken cancellationToken = default);

        Task<ClassWithDetails> GetAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
