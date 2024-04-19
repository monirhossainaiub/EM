using CodersBuilder.EM.Groups;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CodersBuilder.EM.Classes
{
    public class ClassAppService : CrudAppService<
        Class,
        ClassDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateClassDto>,
    IClassAppService
    {
        private readonly IRepository<Group, Guid> _groupRepository;
        IRepository<Class, Guid> _repository;
        IRepository<ClassGroup> _classGrouprepository;
        public ClassAppService(IRepository<Class, Guid> repository,
            IRepository<ClassGroup> classGrouprepository,
            IRepository<Group, Guid> groupRepository)
            : base(repository)
        {
            _groupRepository = groupRepository;
            _repository = repository;
            _classGrouprepository = classGrouprepository;

            //GetPolicyName = ClassStorePermissions.Classes.Default;
            //GetListPolicyName = ClassStorePermissions.Classes.Default;
            //CreatePolicyName = ClassStorePermissions.Classes.Create;
            //UpdatePolicyName = ClassStorePermissions.Classes.Edit;
            //DeletePolicyName = ClassStorePermissions.Classes.Delete;
        }

        //individual list of class and list of group
        public async Task<ClassGroupDto> GetClassGroupLitAsync()
        {
            var classGroupDto = new ClassGroupDto
            {
                Classes = ObjectMapper.Map<List<Class>, List<ClassDto>>(await _repository.GetListAsync()), // Mapping Class entities to ClassDto
                Groups = ObjectMapper.Map<List<Group>, List<GroupDto>>(await _groupRepository.GetListAsync()) // Mapping Group entities to GroupDto
            };

            return classGroupDto;
        }

        public async Task<IEnumerable<Guid>> GetGroupIdsByClassIdAsync(Guid classId)
        {
            List<Guid> groupIds = new List<Guid>();
            var classGroupList = await _classGrouprepository.GetListAsync(cg => cg.ClassId == classId);
            if (classGroupList.Count != 0)
            {
                groupIds.AddRange(classGroupList.Select(cg => cg.GroupId));
            }

            return groupIds;
        }

        //list of registered class and group
        public async Task<IEnumerable<ClassGroupInputDto>> GetRegisteredClassGroupLitAsync(string sorting, int skipCount, int maxResultCount, CancellationToken cancellationToken = default)
        {
            // Get the IQueryable<ClassGroup> from the repository
            var queryable = await _classGrouprepository.GetQueryableAsync();

            // Prepare a query to join classGroup, group, and class entities
            var query = from cg in queryable
                        join g in await _groupRepository.GetQueryableAsync() on cg.GroupId equals g.Id
                        join c in await _repository.GetQueryableAsync() on cg.ClassId equals c.Id
                        select new ClassGroupInputDto
                        {
                            ClassId = cg.ClassId,
                            GroupId = cg.GroupId,
                            ClassName = c.Name,
                            GroupName = g.Name
                        };

            // Execute the query and retrieve the results
            var resultList = query.ToList();

            return resultList;
        }

        public async Task UpdateClassGroupsAsync(Guid classId, List<Guid> selectedGroupIds)
        {
            if (selectedGroupIds == null || !selectedGroupIds.Any())
            {
                // If no groups are selected, clear all existing associations for the class
                var existingAssociations = await _classGrouprepository.GetListAsync(cg => cg.ClassId == classId);
                foreach (var associationToRemove in existingAssociations)
                {
                    await _classGrouprepository.DeleteAsync(associationToRemove);
                }
            }
            else
            {
                // Step 1: Remove associations for the groups to be unselected
                var existingAssociations = await _classGrouprepository.GetListAsync(cg => cg.ClassId == classId);
                var groupsToRemove = existingAssociations.Where(cg => !selectedGroupIds.Contains(cg.GroupId)).ToList();
                foreach (var associationToRemove in groupsToRemove)
                {
                    await _classGrouprepository.DeleteAsync(associationToRemove);
                }

                // Step 2: Add associations for the new groups
                var existingGroupIds = existingAssociations.Select(cg => cg.GroupId).ToList();
                var groupsToAdd = selectedGroupIds.Where(groupId => !existingGroupIds.Contains(groupId)).ToList();
                foreach (var groupId in groupsToAdd)
                {
                    //await _classGrouprepository.InsertAsync(new ClassGroup { ClassId = classId, GroupId = groupId });
                }
            }
        }

    }
}
