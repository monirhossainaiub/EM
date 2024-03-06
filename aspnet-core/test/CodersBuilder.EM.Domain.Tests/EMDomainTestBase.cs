using Volo.Abp.Modularity;

namespace CodersBuilder.EM;

/* Inherit from this class for your domain layer tests. */
public abstract class EMDomainTestBase<TStartupModule> : EMTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
