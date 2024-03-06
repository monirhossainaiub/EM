using CodersBuilder.EM.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace CodersBuilder.EM.Permissions;

public class EMPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(EMPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(EMPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<EMResource>(name);
    }
}
