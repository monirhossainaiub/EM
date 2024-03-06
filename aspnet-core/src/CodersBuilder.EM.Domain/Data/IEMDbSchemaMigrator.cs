using System.Threading.Tasks;

namespace CodersBuilder.EM.Data;

public interface IEMDbSchemaMigrator
{
    Task MigrateAsync();
}
