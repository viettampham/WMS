using AutoMapper;
using WMS.Models;
using WMS.Models.Request.RegisForLunch;
using WMS.Models.Response.Attendance;
using WMS.Models.Response.Audit;
using WMS.Models.Response.Cont;
using WMS.Models.Response.LeaveRequest;
using WMS.Models.Response.User;
namespace WMS.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //CreateMap<User, UserResponseModal>()
            //    .ForMember(
            //    dest => dest.RoleLevel,
            //    opt => opt.MapFrom(src => src.RoleLevelNavigation.RoleLevel)
            //    );

            CreateMap<User, UserResponseModal>();

            CreateMap<Cont, DeclareContResponse>();
            CreateMap<Audit, AuditResponse>();
            CreateMap<AuditDetail, AuditDetailResponse>();
            CreateMap<LeaveRequest, LeaveResponse>();
            CreateMap<AttendanceLog, AttendanceLogResponse>();

        }
    }
}
