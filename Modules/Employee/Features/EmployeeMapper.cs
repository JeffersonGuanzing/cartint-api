using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Employee.DTO;
using cartint_api.Modules.Status.DTO;

namespace cartint_api.Modules.Employee.Features
{
    public class EmployeeMapper : Profile
    {
        public EmployeeMapper()
        {
            CreateMap<EmployeeDTO, employees>()
               .ForMember(dest => dest.bookings, opt => opt.Ignore())
               .ForMember(dest => dest.employee_schedules, opt => opt.Ignore());

            CreateMap<EmployeeDTO, employees>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
