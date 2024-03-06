using Volo.Abp.Modularity;

namespace CodersBuilder.EM;

public abstract class EMApplicationTestBase<TStartupModule> : EMTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
