using Volo.Abp.Modularity;

namespace CodersBuilder.EM;

[DependsOn(
    typeof(EMDomainModule),
    typeof(EMTestBaseModule)
)]
public class EMDomainTestModule : AbpModule
{

}
