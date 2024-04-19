using System;
using Volo.Abp.Application.Dtos;

namespace CodersBuilder.EM.Classes
{
    public class ClassDto : EntityDto<Guid>
    {
        public string Name { get; set; }
    }
}
