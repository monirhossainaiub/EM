using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace CodersBuilder.EM;

[Dependency(ReplaceServices = true)]
public class EMBrandingProvider : DefaultBrandingProvider
{
    public override string AppName => "EM";
}
