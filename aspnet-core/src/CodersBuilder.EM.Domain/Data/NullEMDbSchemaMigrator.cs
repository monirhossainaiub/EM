using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace CodersBuilder.EM.Data;

/* This is used if database provider does't define
 * IEMDbSchemaMigrator implementation.
 */
public class NullEMDbSchemaMigrator : IEMDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
