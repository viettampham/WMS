using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
    }
}
