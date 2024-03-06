using CodersBuilder.EM.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace CodersBuilder.EM.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(EMEntityFrameworkCoreModule),
    typeof(EMApplicationContractsModule)
    )]
public class EMDbMigratorModule : AbpModule
{
}
