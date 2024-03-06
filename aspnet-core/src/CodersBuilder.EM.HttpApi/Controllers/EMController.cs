using CodersBuilder.EM.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace CodersBuilder.EM.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class EMController : AbpControllerBase
{
    protected EMController()
    {
        LocalizationResource = typeof(EMResource);
    }
}
