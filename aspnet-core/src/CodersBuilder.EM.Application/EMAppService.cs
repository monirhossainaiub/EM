using System;
using System.Collections.Generic;
using System.Text;
using CodersBuilder.EM.Localization;
using Volo.Abp.Application.Services;

namespace CodersBuilder.EM;

/* Inherit your application services from this class.
 */
public abstract class EMAppService : ApplicationService
{
    protected EMAppService()
    {
        LocalizationResource = typeof(EMResource);
    }
}
