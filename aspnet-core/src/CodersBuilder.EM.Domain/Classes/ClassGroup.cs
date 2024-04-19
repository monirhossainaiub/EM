using CodersBuilder.EM.Groups;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp.Domain.Entities;

namespace CodersBuilder.EM.Classes
{
    public class ClassGroup : Entity
    {
        public Guid ClassId { get; set; }

        public Guid GroupId { get; set; }

        private ClassGroup()
        {

        }

        public ClassGroup(Guid classId, Guid groupId)
        {
            ClassId = classId;
            GroupId = groupId;
        }

        public override object?[] GetKeys()
        {
            return new object[] { ClassId, GroupId };
        }
    }
}
