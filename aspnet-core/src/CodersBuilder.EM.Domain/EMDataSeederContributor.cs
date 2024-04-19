using CodersBuilder.EM.Classes;
using CodersBuilder.EM.Enums;
using CodersBuilder.EM.Groups;
using CodersBuilder.EM.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;

namespace CodersBuilder.EM
{
    public class EMDataSeederContributor : IDataSeedContributor, ITransientDependency
    {
        private readonly IGuidGenerator _guidGenerator;
        private readonly IRepository<Student, Guid> _studentRepository;
        private readonly IRepository<Group, Guid> _groupRepository;
        private readonly IRepository<Class, Guid> _classRepository;

        public EMDataSeederContributor(IGuidGenerator guidGenerator,
            IRepository<Student, Guid> studentRepository,
            IRepository<Group, Guid> groupRepository,
            IRepository<Class, Guid> classRepository
            )
        {
            _guidGenerator = guidGenerator;
            _studentRepository = studentRepository;
            _groupRepository = groupRepository;
            _classRepository = classRepository;
        }


        //Seed all entities data to this method
        public async Task SeedAsync(DataSeedContext context)
        {
            await SeedStudentAsync();
            await SeedGroupAsync();
            await SeedClassAsync();
        }

        private async Task SeedStudentAsync()
        {
            if (await _studentRepository.GetCountAsync() <= 0)
            {
                await _studentRepository.InsertAsync(
                    new Student
                    {
                        Name = "Abdullah",
                        RollNumber = 1,
                        DateOfBirth = new DateTime(2000, 5, 20),
                        ContactNumber = "987-654-3210",
                        Address = "123 Main Street",
                        Email = "abdullah.doe@example.com",
                        Gender = Gender.Male,
                        EnrollmentDate = new DateTime(2022, 10, 15),
                        Grade = 3.5f
                    },
                    autoSave: true
                );

                await _studentRepository.InsertAsync(
                    new Student
                    {
                        Name = "Alice Johnson",
                        RollNumber = 789,
                        DateOfBirth = new DateTime(2002, 3, 25),
                        ContactNumber = "555-123-4567",
                        Address = "789 Oak Avenue",
                        Email = "alice.johnson@example.com",
                        Gender = Gender.Female,
                        EnrollmentDate = new DateTime(2022, 9, 15),
                        Grade = 3.7f
                    },
                    autoSave: true
                );
            }
        }

        private async Task SeedGroupAsync()
        {
            if (await _groupRepository.GetCountAsync() <= 0)
            {
                await _groupRepository.InsertAsync(
                       new Group(_guidGenerator.Create(), "Science")
                    );

                await _groupRepository.InsertAsync(
                       new Group(_guidGenerator.Create(), "Commerce")
                    );

                await _groupRepository.InsertAsync(
                       new Group(_guidGenerator.Create(), "Arts")
                    );
            }
        }

        private async Task SeedClassAsync()
        {
            if (await _classRepository.GetCountAsync() <= 0)
            {
                await _classRepository.InsertAsync(
                       new Class(_guidGenerator.Create(), "One")
                    );

                await _classRepository.InsertAsync(
                       new Class(_guidGenerator.Create(), "Two")
                    );

                await _classRepository.InsertAsync(
                       new Class(_guidGenerator.Create(), "Three")
                    );

                await _classRepository.InsertAsync(
                       new Class(_guidGenerator.Create(), "Four")
                    );

                await _classRepository.InsertAsync(
                       new Class(_guidGenerator.Create(), "Five")
                    );

                await _classRepository.InsertAsync(
                       new Class(_guidGenerator.Create(), "Six")
                    );

                await _classRepository.InsertAsync(
                       new Class(_guidGenerator.Create(), "Seven")
                    );

                await _classRepository.InsertAsync(
                       new Class(_guidGenerator.Create(), "Eighth")
                    );

                await _classRepository.InsertAsync(
                       new Class(_guidGenerator.Create(), "Nine")
                    );
            }
        }
    }
}
