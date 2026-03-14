using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.EmployeeSchedules.DTO;

namespace cartint_api.Modules.EmployeeSchedules.Features
{
    public class EmployeeSchedulesMapper : Profile
    {
        public EmployeeSchedulesMapper()
        {
            CreateMap<EmployeeSchedulesDTO, employee_schedules>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
