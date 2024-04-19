using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CodersBuilder.EM.Classes
{
    public interface IClassAppService : ICrudAppService<ClassDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateClassDto>
    {
        Task<IEnumerable<Guid>> GetGroupIdsByClassIdAsync(Guid classId);

        //individual list of class and list of group
        Task<ClassGroupDto> GetClassGroupLitAsync();

        //list of registered class and group
        Task<IEnumerable<ClassGroupInputDto>> GetRegisteredClassGroupLitAsync(string sorting, int skipCount, int maxResultCount, CancellationToken cancellationToken= default);
        Task UpdateClassGroupsAsync(Guid classId, List<Guid> selectedGroupIds);
    }
}
