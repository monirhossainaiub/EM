using Volo.Abp.Modularity;

namespace CodersBuilder.EM;

[DependsOn(
    typeof(EMApplicationModule),
    typeof(EMDomainTestModule)
)]
public class EMApplicationTestModule : AbpModule
{

}
