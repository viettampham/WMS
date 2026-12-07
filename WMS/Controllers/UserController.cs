using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WMS.Models.Request.RegisForLunch;
using WMS.Models.Request.User;
using WMS.Services.impl;
using WMS.Services.Service;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService) {
            _userService = userService;
        }

        [HttpPost("search-user")]
        public async Task<IActionResult> SearchUser(GetUserRequest req) {
            var res = await _userService.SearchUser(req);
            return Ok(res);
        }

        [HttpPost("add-user")]
        public async Task<IActionResult> AddUser([FromBody] AddUserRequest req) {
            var res = await _userService.AddUser(req);
            return Ok(res);
        }

        [HttpPost("authentication")]
        public async Task<IActionResult> Authen(AuthenRequest req) {
            var res = await _userService.Authentication(req);
            return Ok(res);
        }

        [HttpPost("update-user")]
        public async Task<IActionResult> UpdateUser(UpdateUserRequest req)
        {
            var res = await _userService.UpdateUser(req);
            return Ok(res);
        }

        [HttpDelete("delete-user{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var res = await _userService.DeleteUser(id);
            return Ok(res);
        }

        [HttpGet("get-role")]
        public async Task<IActionResult> GetDSRole() {
            var res = await _userService.GetRole();
            return Ok(res);
        }

        [HttpGet("get-phongban")]
        public async Task<IActionResult> GetPhongBan() {
            var res = await _userService.GetPhongBan();
            return Ok(res);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest req) {
            var res = await _userService.ChangePassword(req);
            return Ok(res);
        }

        [HttpPost("change-password-by-admin")]
        public async Task<IActionResult> ChangePasswordByAdmin(ChangePasswordByAdminRequest req)
        {
            var res = await _userService.ChangePasswordByAdmin(req);
            return Ok(res);
        }

        [HttpPost("get-manager-direct")]
        public async Task<IActionResult> GetDirectmanager(GetQuanLyTrucTiepRequets req) {
            var res = await _userService.GetQuanLyTT(req);
            return Ok(res);
        }

        [HttpGet("test-access")]
        public IActionResult TestAccess()
        {
            try
            {
                string connStr =
                    @"Provider=Microsoft.ACE.OLEDB.12.0;
            Data Source=D:\Tam\LVL\Proj\Db_ChamCong\WiseEyeOn39\WiseEyeOn39.mdb;
            Jet OLEDB:Database Password=12112009;";
          
                using var conn = new System.Data.OleDb.OleDbConnection(connStr);

                conn.Open();

                return Ok("Connected");
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    ex.Message,
                    ex.StackTrace
                });
            }
        }

        [HttpPost("sync-cham-cong")]
        public async Task<IActionResult> SyncChamCong()
        {
            try
            {
                await _userService.GetDataChamCong();

                return Ok(new
                {
                    Success = true,
                    Message = "Đồng bộ chấm công thành công"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message,
                    Detail = ex.InnerException?.Message
                });
            }
        }

        [HttpPost("search-cham-cong")]
        public async Task<IActionResult> SearchChamCong(SearchInOutRequest req) {
            var res = await _userService.SearchDataChamCong(req);
            return Ok(res);
        }



        [HttpPost("import-data-lunch")]
        public async Task<IActionResult> ImportLunchDetail(ImportLunchRequest req)
        {
            var result = await _userService.ImportListLunchDetail(req);
            return Ok(result);
        }

        [HttpPost("regis-for-lunch")]
        public async Task<IActionResult> RegisForLunch(RegisForLunchRequest req) {
            var res = await _userService.RegisForLunch(req);
            return Ok(res);
        }

        [HttpPost("get-paging-RegisForLunch")]
        public async Task<IActionResult> GetPagingRegisForLunch(GetRegisForLunchRequest req) {
            var res = await _userService.GetPagingRegisForLunch(req);
            return Ok(res);
        }

        [HttpPost("get-paging-RegisForLunchDetail")]
        public async Task<IActionResult> GetPagingRegisForLunchDetail(GetRegisForLunchDetail req)
        {
            var res = await _userService.GetPagingRegisForLunchDetail(req);
            return Ok(res);
        }

        [HttpPost("get-paging-ds-diem-danh-an-trua")]
        public async Task<IActionResult> GetpagingDsDiemDanhAnTrua(GetDsDiemDanhRequest req) {
            var res = await _userService.GetDsDiemDanhAnTrua(req);
            return Ok(res);
        }

        [HttpPost("get-regis-detail-by-id")]
        public async Task<IActionResult> GetDetailLunchById( GetDetailRequest req){
            var res = await _userService.GetDetailLunchById(req);
            return Ok(res);
        }

        [HttpPost("xac-nhan-an-trua")]
        public async Task<IActionResult> XacNhanAnTrua(XacNhanAnTrua req) { 
            var res = await _userService.XacNhanAnTrua(req);
            return Ok(res);
        }

        [HttpPost("get-data-count-regis-lunch")]
        public async Task<IActionResult> GetDataCountLunchDetail(GetDataCountLunchDetailReq req) {
            var res = await _userService.GetDataCountLunchDetail(req);
            return Ok(res);
        }
    }
}
