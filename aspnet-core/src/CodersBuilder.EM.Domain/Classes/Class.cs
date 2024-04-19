using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Xml.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;

namespace CodersBuilder.EM.Classes
{
    public class Class : FullAuditedAggregateRoot<Guid>
    {
        public string Name { get; set; }

        public ICollection<ClassGroup> Groups { get; set; }

        private Class()
        {

        }

        public Class(Guid id, string name) : base(id)
        {
            SetName(name);
            Groups = new Collection<ClassGroup>();
        }

        public void SetName(string name) 
        { 
            Name = Check.NotNullOrWhiteSpace(name, nameof(name), 
                ClassConsts.MaxNameLength); 
        }

        public void AddGroup(Guid groupId)
        {
            Check.NotNull(groupId, nameof(groupId));

            if (IsInGroup(groupId))
            {
                //already exists 
                return;
            }

            //add to groups list
            Groups.Add(new ClassGroup(classId: Id, groupId));
        }

        public void RemoveGroup(Guid groupId)
        {
            Check.NotNull(groupId, nameof(groupId));

            if (IsInGroup(groupId))
            {
                return;
            }

            Groups.RemoveAll(x => x.GroupId == groupId);
        }

        public void RemoveAllCategoriesExceptGivenIds(List<Guid> groupIds)
        {
            Check.NotNull(groupIds, nameof(groupIds));

            Groups.RemoveAll(x => !groupIds.Contains(x.GroupId));
        }

        //Remove all groups for this class
        public void RemoveAllGroups()
        {
            Groups.RemoveAll(x => x.ClassId == Id);
        }

        private bool IsInGroup(Guid groupId)
        {
            return Groups.Any(x => x.GroupId == groupId);
        }
    }
}
