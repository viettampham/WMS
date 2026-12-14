using WMS.Models;
using WMS.Models.Request.AttendanceLogs;
using WMS.Models.Request.RegisForLunch;
using WMS.Models.Request.User;
using WMS.Models.Response.Attendance;
using WMS.Models.Response.Common;
using WMS.Models.Response.Role;
using WMS.Models.Response.User;

namespace WMS.Services.impl
{
    public interface IUserService
    {
        Task<CommonResponseModel<PagingResponse<UserResponseModal>>> SearchUser(GetUserRequest request);
        Task<CommonResponseModel<string>> AddUser(AddUserRequest request);
        Task<CommonResponseModel<string>> UpdateUser(UpdateUserRequest request);
        Task<CommonResponseModel<string>> DeleteUser(int id);
        Task<CommonResponseModel<string>> Authentication(AuthenRequest request);

        Task<CommonResponseModel<RoleResponse>> GetRole();
        Task<CommonResponseModel<Department>> GetPhongBan();
        Task<CommonResponseModel<UserResponseModal>> GetQuanLyTT(GetQuanLyTrucTiepRequets req);
        Task<CommonResponseModel<string>> ChangePassword(ChangePasswordRequest req);
        Task<CommonResponseModel<string>> ChangePasswordByAdmin(ChangePasswordByAdminRequest req);

        Task<CommonResponseModel<string>> RegisForLunch(RegisForLunchRequest req);

        Task<CommonResponseModel<string>> ImportListLunchDetail(ImportLunchRequest req);

        Task<CommonResponseModel<PagingResponse<RegisForLunch>>> GetPagingRegisForLunch(GetRegisForLunchRequest req);

        Task<CommonResponseModel<PagingResponse<RegisForLunchDetail>>> GetPagingRegisForLunchDetail(GetRegisForLunchDetail req);

        Task<CommonResponseModel<PagingResponse<RegisForLunchDetail>>> GetDsDiemDanhAnTrua(GetDsDiemDanhRequest req);

        Task<CommonResponseModel<DataCountLunchDetail>> GetDataCountLunchDetail(GetDataCountLunchDetailReq req);

        Task<CommonResponseModel<RegisForLunchDetail>> GetDetailLunchById(GetDetailRequest req);
        Task<CommonResponseModel<string>> XacNhanAnTrua(XacNhanAnTrua req);

        Task<CommonResponseModel<string>> AutoRegisLunch();

        Task<CommonResponseModel<string>> SyncAttendanceLog();

        Task<CommonResponseModel<PagingResponse<AttendanceLogResponse>>> GetPagingAttendanceLog(GetPagingAttendanceLog req);
        Task<CommonResponseModel<CountThongKeChamCong>> GetCountThongkeChamCong();

    }
}
