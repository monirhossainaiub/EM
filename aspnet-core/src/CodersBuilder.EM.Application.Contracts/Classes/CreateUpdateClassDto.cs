using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CodersBuilder.EM.Classes
{
    public class CreateUpdateClassDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
    }
}
