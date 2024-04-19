using System;
using Volo.Abp.Application.Dtos;

namespace CodersBuilder.EM.Groups
{
    public class GroupDto : EntityDto<Guid>
    {
        public string Name { get; set; }
    }
}
