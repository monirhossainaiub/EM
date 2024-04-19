using CodersBuilder.EM.Classes;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;

namespace CodersBuilder.EM.Groups
{
    public class Group : AuditedAggregateRoot<Guid>
    {
        public string Name { get; set; }

        //public ICollection<ClassGroup> ClassGroups { get; set; }

        /* This constructor is for deserialization / ORM purpose */
        private Group()
        {

        }


        public Group(Guid id, string name) : base(id)
        {
            SetName(name);
            //ClassGroups = new Collection<ClassGroup>();
        }

        public Group SetName(string name) 
        { 
            Name = Check.NotNullOrWhiteSpace(name, nameof(name), 
            GroupConsts.MaxNameLength); 
            return this; 
        }
    }
}
