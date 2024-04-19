using System;
using Volo.Abp.Auditing;

namespace CodersBuilder.EM.Classes
{
    public class ClassWithDetails : IHasCreationTime
    {
        public Guid Id { get; set; }   
        public string Name { get; set; }
        public string[] GroupNames { get; set; }
        public DateTime CreationTime { get; set; }
    }
}
