using CodersBuilder.EM.Samples;
using Xunit;

namespace CodersBuilder.EM.EntityFrameworkCore.Applications;

[Collection(EMTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<EMEntityFrameworkCoreTestModule>
{

}
