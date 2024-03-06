using CodersBuilder.EM.Samples;
using Xunit;

namespace CodersBuilder.EM.EntityFrameworkCore.Domains;

[Collection(EMTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<EMEntityFrameworkCoreTestModule>
{

}
