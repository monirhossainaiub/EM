using Volo.Abp.Settings;

namespace CodersBuilder.EM.Settings;

public class EMSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(EMSettings.MySetting1));
    }
}
