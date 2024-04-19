using AutoMapper;
using CodersBuilder.EM.Classes;
using CodersBuilder.EM.Groups;
using CodersBuilder.EM.Students;

namespace CodersBuilder.EM;

public class EMApplicationAutoMapperProfile : Profile
{
    public EMApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */

        //Student
        CreateMap<Student, StudentDto>(); // Map Student to StudentDto
        //CreateMap<StudentDto, Student>(); // Map StudentDto to Student
        CreateMap<CreateUpdateStudentDto, Student>();

        //Group
        CreateMap<Group, GroupDto>();
        CreateMap<CreateUpdateGroupDto, Group>();

        //Group
        CreateMap<Class, ClassDto>();
        CreateMap<CreateUpdateClassDto, Class>();

        //ClassGroup
        CreateMap<Class, ClassDto>();

    }
}
