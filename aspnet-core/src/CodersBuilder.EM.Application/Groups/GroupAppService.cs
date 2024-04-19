using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CodersBuilder.EM.Groups
{
    public class GroupAppService : CrudAppService<
        Group,
        GroupDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateGroupDto>,
    IGroupAppService
    {
        public GroupAppService(IRepository<Group, Guid> repository)
            : base(repository)
        {
            //GetPolicyName = GroupStorePermissions.Groups.Default;
            //GetListPolicyName = GroupStorePermissions.Groups.Default;
            //CreatePolicyName = GroupStorePermissions.Groups.Create;
            //UpdatePolicyName = GroupStorePermissions.Groups.Edit;
            //DeletePolicyName = GroupStorePermissions.Groups.Delete;
        }
    }
}
