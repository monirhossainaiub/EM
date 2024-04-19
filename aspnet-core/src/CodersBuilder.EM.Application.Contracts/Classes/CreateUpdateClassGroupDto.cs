using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CodersBuilder.EM.Classes
{
    public class CreateUpdateClassGroupDto : EntityDto<Guid>
    {
        public Guid ClassId { get; set; }
        public Guid GroupId { get; set; }
    }
}
