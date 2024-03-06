using Xunit;

namespace CodersBuilder.EM.EntityFrameworkCore;

[CollectionDefinition(EMTestConsts.CollectionDefinitionName)]
public class EMEntityFrameworkCoreCollection : ICollectionFixture<EMEntityFrameworkCoreFixture>
{

}
