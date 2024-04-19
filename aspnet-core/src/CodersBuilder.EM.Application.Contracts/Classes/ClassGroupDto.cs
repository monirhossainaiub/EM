using CodersBuilder.EM.Groups;
using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace CodersBuilder.EM.Classes
{
    public class ClassGroupDto : EntityDto<Guid>
    {
        public List<ClassDto> Classes { get; set; }
        public List<GroupDto> Groups { get; set; }
    }
}
