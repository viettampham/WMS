using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Runtime.InteropServices;
using WMS.Models.Request.AttendanceLogs;
using WMS.Models.Request.RegisForLunch;
using WMS.Models.Request.User;
using WMS.Services.impl;
using WMS.Services.Service;
using zkemkeeper;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("search-user")]
        public async Task<IActionResult> SearchUser(GetUserRequest req)
        {
            var res = await _userService.SearchUser(req);
            return Ok(res);
        }

        [HttpPost("add-user")]
        public async Task<IActionResult> AddUser([FromBody] AddUserRequest req)
        {
            var res = await _userService.AddUser(req);
            return Ok(res);
        }

        [HttpPost("authentication")]
        public async Task<IActionResult> Authen(AuthenRequest req)
        {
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
        public async Task<IActionResult> GetDSRole()
        {
            var res = await _userService.GetRole();
            return Ok(res);
        }

        [HttpGet("get-phongban")]
        public async Task<IActionResult> GetPhongBan()
        {
            var res = await _userService.GetPhongBan();
            return Ok(res);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest req)
        {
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
        public async Task<IActionResult> GetDirectmanager(GetQuanLyTrucTiepRequets req)
        {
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


        [HttpPost("get-paging-RegisForLunch")]
        public async Task<IActionResult> GetPagingRegisForLunch(GetRegisForLunchRequest req)
        {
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
        public async Task<IActionResult> GetpagingDsDiemDanhAnTrua(GetDsDiemDanhRequest req)
        {
            var res = await _userService.GetDsDiemDanhAnTrua(req);
            return Ok(res);
        }

        [HttpPost("get-regis-detail-by-id")]
        public async Task<IActionResult> GetDetailLunchById(GetDetailRequest req)
        {
            var res = await _userService.GetDetailLunchById(req);
            return Ok(res);
        }

        [HttpPost("xac-nhan-an-trua")]
        public async Task<IActionResult> XacNhanAnTrua(XacNhanAnTrua req)
        {
            var res = await _userService.XacNhanAnTrua(req);
            return Ok(res);
        }

        [HttpPost("get-data-count-regis-lunch")]
        public async Task<IActionResult> GetDataCountLunchDetail(GetDataCountLunchDetailReq req)
        {
            var res = await _userService.GetDataCountLunchDetail(req);
            return Ok(res);
        }

        [HttpGet("test-connect")]
        public IActionResult TestConnect()
        {
            const string ip = "192.168.1.50";
            const int port = 4370;

            CZKEM? zk = null;

            try
            {
                zk = new CZKEM();

                bool connected = zk.Connect_Net(ip, port);

                if (connected)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Kết nối máy chấm công thành công!",
                        ip,
                        port
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Kết nối thất bại!",
                    ip,
                    port
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
            finally
            {
                if (zk != null)
                {
                    try
                    {
                        zk.Disconnect();
                    }
                    catch { }

                    Marshal.ReleaseComObject(zk);
                }
            }
        }


        [HttpGet("get-logs")]
        public IActionResult GetAttendanceLogs()
        {
            const string ip = "192.168.1.50";
            const int port = 4370;
            const int machineNumber = 1;
            const int limit = 10;

            CZKEM? zk = null;
            var logs = new List<object>();

            try
            {
                zk = new CZKEM();

                if (!zk.Connect_Net(ip, port))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Kết nối máy chấm công thất bại"
                    });
                }

                if (!zk.ReadGeneralLogData(machineNumber))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Không đọc được dữ liệu chấm công"
                    });
                }

                string enrollNumber;
                int verifyMode, inOutMode;
                int year, month, day;
                int hour, minute, second;
                int workCode = 0;

                while (logs.Count < limit &&
                       zk.SSR_GetGeneralLogData(
                           machineNumber,
                           out enrollNumber,
                           out verifyMode,
                           out inOutMode,
                           out year,
                           out month,
                           out day,
                           out hour,
                           out minute,
                           out second,
                           ref workCode))
                {
                    logs.Add(new
                    {
                        EmployeeCode = enrollNumber,
                        VerifyMode = verifyMode,
                        InOutMode = inOutMode,
                        CheckTime = new DateTime(
                            year, month, day,
                            hour, minute, second),
                        WorkCode = workCode
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Lấy dữ liệu chấm công thành công",
                    totalRecords = logs.Count,
                    data = logs
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
            finally
            {
                if (zk != null)
                {
                    try { zk.Disconnect(); } catch { }

                    if (Marshal.IsComObject(zk))
                        Marshal.ReleaseComObject(zk);
                }
            }
        }


        [HttpGet("get-logs-datetime")]
        public IActionResult GetLogs(
                DateTime fromDate,
                DateTime toDate)
        {
            CZKEM? zk = null;

            try
            {
                // Kiểm tra khoảng ngày
                if (fromDate.Date > toDate.Date)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Ngày bắt đầu không được lớn hơn ngày kết thúc."
                    });
                }

                zk = new CZKEM();

                bool connected = zk.Connect_Net("192.168.1.50", 4370);

                if (!connected)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Không kết nối được máy chấm công."
                    });
                }

                int machineNumber = 1;

                // Đọc dữ liệu chấm công từ máy vào bộ nhớ đệm của SDK
                bool readSuccess = zk.ReadGeneralLogData(machineNumber);

                if (!readSuccess)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Không đọc được dữ liệu chấm công."
                    });
                }

                var logs = new List<object>();

                string enrollNumber;
                int verifyMode;
                int inOutMode;
                int year, month, day, hour, minute, second;
                int workCode = 0;

                // Đọc từng bản ghi từ bộ nhớ đệm SDK
                while (zk.SSR_GetGeneralLogData(
                    machineNumber,
                    out enrollNumber,
                    out verifyMode,
                    out inOutMode,
                    out year,
                    out month,
                    out day,
                    out hour,
                    out minute,
                    out second,
                    ref workCode))
                {
                    DateTime checkTime;

                    try
                    {
                        checkTime = new DateTime(
                            year, month, day,
                            hour, minute, second);
                    }
                    catch
                    {
                        continue;
                    }

                    // Lọc theo khoảng ngày, bao gồm toàn bộ ngày kết thúc
                    if (checkTime.Date >= fromDate.Date &&
                        checkTime.Date <= toDate.Date)
                    {
                        logs.Add(new
                        {
                            EmployeeCode = enrollNumber,
                            VerifyMode = verifyMode,
                            InOutMode = inOutMode,
                            CheckTime = checkTime,
                            WorkCode = workCode
                        });
                    }
                }

                return Ok(new
                {
                    success = true,
                    total = logs.Count,
                    fromDate = fromDate.Date,
                    toDate = toDate.Date,
                    data = logs
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
            finally
            {
                if (zk != null)
                {
                    try
                    {
                        zk.Disconnect();
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(zk);
                    }
                    catch
                    {
                        // Bỏ qua lỗi giải phóng COM
                    }
                }
            }
        }

        [HttpGet("sync-attendance-logs")]
        public async Task<IActionResult> SyncAttendanceLog()
        {
            var res = await _userService.SyncAttendanceLog();
            return Ok(res);
        }

        [HttpPost("get-paging-attendance-logs")]
        public async Task<IActionResult> GetpagingAttendanceLogs([FromBody] GetPagingAttendanceLog req)
        {
            var res = await _userService.GetPagingAttendanceLog(req);
            return Ok(res);
        }

        [HttpGet("get-thong-ke-cham-cong")]
        public async Task<IActionResult> GetThongKeChamCong() {
            var res = await _userService.GetCountThongkeChamCong();
            return Ok(res);
        }

        [HttpPost("gAuto-regis-lunch")]
        public async Task<IActionResult> AutoRegisLunch() {
            var res = await _userService.AutoRegisLunch();
            return Ok(res);
        }

    }
}
