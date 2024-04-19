using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CodersBuilder.EM.Groups
{
    public interface IGroupAppService : ICrudAppService<GroupDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateGroupDto>
    {
    }
}
