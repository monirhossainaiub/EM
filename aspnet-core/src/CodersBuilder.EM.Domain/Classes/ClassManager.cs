using CodersBuilder.EM.Groups;
using JetBrains.Annotations;
using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp;
using System.Linq;

namespace CodersBuilder.EM.Classes
{
    public class ClassManager : DomainService
    {
        private readonly IClassRepository _classRepository;
        private readonly IRepository<Group, Guid> _groupRepository;

        public ClassManager(IClassRepository classRepository, IRepository<Group, Guid> groupRepository)
        {
            _classRepository = classRepository;
            _groupRepository = groupRepository;
        }

        public async Task CreateAsync(string name, [CanBeNull]string[] groupNames)
        {
            var cls = new Class(GuidGenerator.Create(), name);


        }

        private async Task SetGroupsAsync(Class cls, [CanBeNull] string[] groupNames)
        {
            if(groupNames == null || !groupNames.Any())
            {
                cls.RemoveAllGroups();
                return;
            }

            var query = (await _groupRepository.GetQueryableAsync())
                .Where(x => groupNames.Contains(x.Name))
                .Select(x => x.Id)
                .Distinct();

            var groupIds = await AsyncExecuter.ToListAsync(query);
            if (!groupIds.Any())
            {
                return;
            }

            cls.RemoveAllCategoriesExceptGivenIds(groupIds);

            foreach (var groupId in groupIds) 
            {
                cls.AddGroup(groupId);
            }
        }
    }
}
