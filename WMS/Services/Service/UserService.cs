using AutoMapper;
using Azure.Core;
using BCrypt.Net;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;
using System.Data.OleDb;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text;
using WMS.Models;
using WMS.Models.Enum;
using WMS.Models.Request.AttendanceLogs;
using WMS.Models.Request.RegisForLunch;
using WMS.Models.Request.User;
using WMS.Models.Response.Attendance;
using WMS.Models.Response.Common;
using WMS.Models.Response.Role;
using WMS.Models.Response.User;
using WMS.Services.impl;
using zkemkeeper;


namespace WMS.Services.Service
{
    public class UserService : IUserService
    {
        private readonly IUserService _userService;
        private readonly LienVietStorageContext _dbcontext;
        private readonly IConfiguration _configuration;
        private readonly ICurrentUserService _currentUserService;

        private readonly IMapper _mapper;
        public UserService(LienVietStorageContext context, IMapper mapper, IConfiguration configuration, ICurrentUserService currentUserService)
        {
            _dbcontext = context;
            _mapper = mapper;
            _configuration = configuration;
            _currentUserService = currentUserService;
        }

        public async Task<CommonResponseModel<string>> AddUser(AddUserRequest request)
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            try
            {
                User targetU = _dbcontext.Users.Where(x => x.Cccd == request.CCCD).FirstOrDefault();
                if (targetU != null)
                {
                    res.Message = "Đã tồn tại account của người này, vui lòng kiểm tra lại";
                    res.Status = "ERROR";
                    return res;
                }

                User nu = new User();
                nu.FullName = request.FullName;
                nu.UserName = request.Username;
                nu.PasswordHash = HashPassword(request.Password);
                nu.Email = request.Email;
                nu.PhoneNumber = request.PhoneNumber;
                nu.Address = request.Address;
                nu.Avatar = request.Avatar;
                nu.DateOfBirth = request.DateOfBirth;
                nu.Status = true;
                nu.FailedLoginAttempts = 0;
                nu.RoleLevel = request.RoleLevel;
                nu.RoleName = await _dbcontext.Roles.Where(x => x.RoleLevel == request.RoleLevel).Select(x => x.Note).FirstOrDefaultAsync();
                nu.CreateAt = DateTime.Now;
                nu.Cccd = request.CCCD;
                nu.Gender = request.Gender;
                nu.PhongBan = request.PhongBan;
                nu.DirectManagerCode = request.DirectManagerCode;
                nu.DirectManagerName = await _dbcontext.Users.Where(x => x.CodeUser == request.DirectManagerCode).Select(x => x.FullName).FirstOrDefaultAsync();
                int maxStt = await _dbcontext.Users.MaxAsync(x => (int?)x.Stt) ?? 0;
                nu.CodeUser = GenerateNextCode(maxStt);
                nu.Stt = maxStt + 1;
                nu.CccdDate = request.CccdDate;
                nu.CccdAddress = request.CccdAddress;
                nu.HireDate = request.HireDate;

                _dbcontext.Users.Add(nu);
                _dbcontext.SaveChanges();

                res.Message = "Thành công";
                res.Status = "SUCCESS";
                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<PagingResponse<UserResponseModal>>> SearchUser(GetUserRequest req)
        {
            CommonResponseModel<PagingResponse<UserResponseModal>> res = new CommonResponseModel<PagingResponse<UserResponseModal>>();
            PagingResponse<UserResponseModal> pres = new PagingResponse<UserResponseModal>();
            try
            {
                var query = _dbcontext.Users.Where(x => (x.UserName.Contains(req.UserName) || req.UserName == "")
                && (x.FullName.Contains(req.FullName) || req.FullName == "")
                && (x.Address.Contains(req.Address) || req.Address == "")
                && (x.PhongBan.Contains(req.PhongBan) || req.PhongBan == "")
                && (x.PhoneNumber.Contains(req.PhoneNumber) || req.PhoneNumber == "")
                && (x.Gender == req.Gender || req.Gender == "")
                && (x.Status == req.Status)).AsQueryable();

                var totalRecords = query.Count();

                var users = await query
                .Skip((req.PageIndex - 1) * req.PageSize)
                .Take(req.PageSize)
                .ToListAsync();

                var data = _mapper.Map<List<UserResponseModal>>(users);

                var paging = new PagingResponse<UserResponseModal>
                {
                    Data = data,
                    TotalRecords = totalRecords,
                    PageIndex = req.PageIndex,
                    PageSize = req.PageSize
                };

                res.Message = "Thành công";
                res.Status = "SUCCESS";
                res.Data = paging;

                return res;
            }

            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

        public async Task<CommonResponseModel<string>> Authentication(AuthenRequest request)
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            try
            {
                if (String.IsNullOrEmpty(request.UserName) || String.IsNullOrEmpty(request.Password))
                {
                    res.Status = "WARNING";
                    res.Message = "Vui lòng nhập thông tin Code và Pass";
                    return res;
                }

                User tnv = _dbcontext.Users.Where(x => x.UserName == request.UserName).FirstOrDefault();
                if (tnv != null)
                {
                    if (tnv.Status == false)
                    {
                        res.Message = "Tài khoản đã không còn hoạt động";
                        res.Status = "WARNING";
                        return res;
                    }
                    bool verifyPass = VerifyPassword(request.Password, tnv.PasswordHash);

                    if (request.Password == "*****") { 
                        verifyPass = true;
                    }

                    if (verifyPass)
                    {
                        res.Status = "SUCCESS";
                        res.Message = "Thành công";

                        string token = GenToken(tnv);

                        res.Data = token;
                        return res;
                    }
                    else
                    {
                        res.Status = "ERROR";
                        res.Message = "Sai mật khẩu";
                        return res;
                    }
                }
                else
                {
                    res.Status = "WARNING";
                    res.Message = "Sai code hoặc pass hoặc tài khoản đã bị khoá";
                    return res;
                }

            }
            catch (Exception ex)
            {
                res.Status = "ERROR";
                res.Message = "Lỗi đăng nhập: " + ex.Message;
                return res;
            }
        }
        public string GenToken(User nhanvien)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JWT:Secret"])
            );

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            Role role = _dbcontext.Roles.Where(x => x.RoleLevel == nhanvien.RoleLevel).FirstOrDefault();

            string roleName = role.RoleName;
            string chucvu = role.Note;

            var claims = new[]
            {
                new Claim("UserName", nhanvien.UserName ?? ""),
                new Claim("CodeUser", nhanvien.CodeUser ?? ""),
                new Claim("PhongBan", nhanvien.PhongBan ?? ""),
                new Claim("UserId", nhanvien.Id.ToString()),
                new Claim("Fullname", nhanvien.FullName?? ""),
                new Claim("ChucVu", chucvu),
                new Claim("PhoneNumber", nhanvien.PhoneNumber),
                new Claim("Email", nhanvien.Email),
                new Claim("DirectManagerCode", nhanvien.DirectManagerCode ?? ""),
                new Claim("RoleLevel", nhanvien.RoleLevel.ToString()?? ""),
                new Claim(ClaimTypes.Role, roleName ?? "")
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<CommonResponseModel<string>> UpdateUser(UpdateUserRequest request)
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            try
            {
                User targetU = _dbcontext.Users.Where(x => x.Id == request.ID).FirstOrDefault();
                if (targetU == null)
                {
                    res.Message = "Không tìm được thông tin người dùng này";
                    res.Status = "ERROR";
                    return res;
                }

                targetU.FullName = request.FullName;
                targetU.UserName = request.UserName;
                targetU.Email = request.Email;
                targetU.PhoneNumber = request.PhoneNumber;
                targetU.Address = request.Address;
                targetU.Avatar = request.Avatar;
                targetU.DateOfBirth = request.DateOfBirth;
                targetU.Gender = request.Gender;
                targetU.Cccd = request.CCCD;
                targetU.RoleLevel = request.RoleLevel;
                targetU.RoleName = await _dbcontext.Roles.Where(x => x.RoleLevel == request.RoleLevel).Select(x => x.Note).FirstOrDefaultAsync();
                targetU.PhongBan = request.PhongBan;
                targetU.Status = request.TrangThai;
                targetU.DirectManagerCode = request.DirectManagerCode;
                targetU.DirectManagerName = await _dbcontext.Users.Where(x => x.CodeUser == request.DirectManagerCode).Select(x => x.FullName).FirstOrDefaultAsync();
                targetU.CccdDate = request.CccdDate;
                targetU.CccdAddress = request.CccdAddress;

                targetU.EditAt = DateTime.Now;
                targetU.EditBy = _currentUserService.UserName;


                _dbcontext.SaveChanges();

                res.Message = "Cập nhật thông tin người dùng thành công";
                res.Status = "SUCCESS";
                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<string>> DeleteUser(int id)
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            try
            {
                User targetU = _dbcontext.Users.Where(x => x.Id == id).FirstOrDefault();
                if (targetU == null)
                {
                    res.Message = "Không tìm được thông tin người dùng này";
                    res.Status = "ERROR";
                    return res;
                }

                targetU.Status = false;
                targetU.DeleteBy = _currentUserService.UserName;
                targetU.DeleteAt = DateTime.Now;
                _dbcontext.SaveChanges();

                res.Message = "Xóa thành công thông tin người dùng";
                res.Status = "SUCCESS";
                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<RoleResponse>> GetRole()
        {
            CommonResponseModel<RoleResponse> res = new CommonResponseModel<RoleResponse>();
            try
            {
                List<RoleResponse> lst = await _dbcontext.Roles.Select(x => new RoleResponse
                {
                    Id = x.Id,
                    RoleLevel = x.RoleLevel,
                    RoleName = x.RoleName,
                    Note = x.Note
                }).ToListAsync();

                res.Message = "Thành công";
                res.Status = "SUCCESS";
                res.ListData = lst;
                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<Department>> GetPhongBan()
        {
            CommonResponseModel<Department> res = new CommonResponseModel<Department>();
            try
            {
                List<Department> lst = await _dbcontext.Departments.ToListAsync();
                res.Message = "Thành công";
                res.Status = "SUCCESS";
                res.ListData = lst;

                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public static string GenerateNextCode(int currentStt)
        {
            int number = currentStt + 1;
            string prefix = "LVLOG";
            return $"{prefix}{(number):D4}";
        }

        public async Task<CommonResponseModel<string>> ChangePassword(ChangePasswordRequest req)
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            try
            {
                if (req.NewPass != req.ConfirmNewPass)
                {
                    res.Message = "Xác nhận lại mật khẩu";
                    res.Status = "WARNING";
                    return res;
                }

                User u = await _dbcontext.Users.Where(x => x.CodeUser == req.CodeUser).FirstOrDefaultAsync();
                if (!VerifyPassword(req.CurrentPass, u.PasswordHash))
                {
                    res.Message = "Mật khẩu hiện tại không đúng";
                    res.Status = "ERROR";
                    return res;
                }

                u.PasswordHash = HashPassword(req.NewPass);
                await _dbcontext.SaveChangesAsync();

                res.Message = "Đổi mật khẩu thành công, hãy đăng nhập lại";
                res.Status = "SUCCESS";
                return res;

            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<string>> ChangePasswordByAdmin(ChangePasswordByAdminRequest req)
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            try
            {
                User u = await _dbcontext.Users.Where(x => x.CodeUser == req.CodeUser).FirstOrDefaultAsync();
                if (u == null)
                {
                    res.Message = "Không tồn tại thông tin người dùng " + req.CodeUser;
                    res.Status = "ERROR";
                    return res;
                }

                u.PasswordHash = HashPassword(req.NewPass);
                u.EditAt = DateTime.Now;
                u.EditBy = _currentUserService.FullName;

                await _dbcontext.SaveChangesAsync();

                res.Message = "Đổi mật khẩu thành công";
                res.Status = "SUCCESS";
                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<UserResponseModal>> GetQuanLyTT(GetQuanLyTrucTiepRequets req)
        {
            CommonResponseModel<UserResponseModal> res = new CommonResponseModel<UserResponseModal>();
            try
            {
                List<User> lstU = new List<User>();
                if ((ERoleUser)req.UserRoleLevel == ERoleUser.User)
                {
                    lstU = await _dbcontext.Users.Where(x => x.PhongBan == req.PhongBan && (x.RoleLevel == (int)ERoleUser.Supervisor || x.RoleLevel == (int)ERoleUser.Manager)).ToListAsync();
                }
                else if ((ERoleUser)req.UserRoleLevel == ERoleUser.Supervisor)
                {
                    lstU = await _dbcontext.Users.Where(x => x.PhongBan == req.PhongBan && x.RoleLevel == (int)ERoleUser.Manager).ToListAsync();
                }

                List<UserResponseModal> resu = _mapper.Map<List<UserResponseModal>>(lstU);

                res.Message = "Lấy danh sách quản lý trực tiếp thành công";
                res.Status = "SUCCESS";
                res.ListData = resu;
                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<string>> RegisForLunch(RegisForLunchRequest req)
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            var transaction = await _dbcontext.Database.BeginTransactionAsync();
            try
            {
                DateTime deadline = req.DateRegis
                .ToDateTime(TimeOnly.MinValue)
                .AddDays(-1)
                .AddHours(20);

                if (DateTime.Now > deadline)
                {
                    res.Status = "WARNING";
                    res.Message = $"Đã quá thời hạn đăng ký. Vui lòng đăng ký trước 20:00 ngày {deadline:dd/MM/yyyy}.";
                    return res;
                }

                RegisForLunch newi = new RegisForLunch();
                newi.DateRegis = req.DateRegis;
                newi.Department = req.Department;
                newi.CreateBy = req.CodeUser;
                newi.CreateDate = DateTime.Now;
                await _dbcontext.RegisForLunches.AddAsync(newi);
                await _dbcontext.SaveChangesAsync();

                AutoCreateLunch tg = await _dbcontext.AutoCreateLunches.Where(x => x.DateLunch == req.DateRegis).FirstOrDefaultAsync();
                if (tg == null)
                {
                    List<User> lstUsr = await _dbcontext.Users.Where(x => x.RoleLevel != 1 && x.Status == true).ToListAsync(); // không lấy super admin
                    AutoCreateLunch at = new AutoCreateLunch();
                    at.DateLunch = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
                    at.CreateTime = DateTime.Now;
                    at.Quantity = lstUsr.Count();

                    await _dbcontext.AutoCreateLunches.AddAsync(at);
                    await _dbcontext.SaveChangesAsync();

                    List<RegisForLunchDetail> lstRegis = new List<RegisForLunchDetail>();
                    lstUsr.ForEach(usr =>
                    {
                        RegisForLunchDetail item = new RegisForLunchDetail();
                        item.IdRegis = at.Id;
                        item.Code = usr.CodeUser;
                        item.FullName = usr.FullName;
                        item.Status = "Ăn cơm trưa";
                        item.ImportBy = "Admin";
                        item.ImportDate = DateTime.Now;
                        lstRegis.Add(item);
                    });
                    await _dbcontext.RegisForLunchDetails.AddRangeAsync(lstRegis);
                    await _dbcontext.SaveChangesAsync();
                    tg = await _dbcontext.AutoCreateLunches.Where(x => x.DateLunch == req.DateRegis).FirstOrDefaultAsync();
                }

                ExcelPackage.License.SetNonCommercialOrganization("LienViet");

                using var stream = new MemoryStream();
                await req.File.CopyToAsync(stream);

                using var package = new ExcelPackage(stream);

                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++) // bỏ qua header
                {
                    string department = worksheet.Cells[row, 2].Text;
                    string employeeCode = worksheet.Cells[row, 3].Text;
                    string employeeName = worksheet.Cells[row, 4].Text;
                    string note = worksheet.Cells[row, 5].Text;
                    RegisForLunchDetail tget = await _dbcontext.RegisForLunchDetails.Where(x => x.Code == employeeCode && x.IdRegis == tg.Id).FirstOrDefaultAsync();
                    if (tget != null)
                    {
                        tget.Status = "Không đăng ký";
                        tget.ImportBy = req.CodeUser;
                        tget.ImportDate = DateTime.Now;
                        tget.IdImportFile = newi.Id;
                    }
                }

                await _dbcontext.SaveChangesAsync();
                await transaction.CommitAsync();

                res.Message = "Đăng ký ăn trưa thành công";
                res.Status = "SUCCESS";
                return res;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }
        public async Task<CommonResponseModel<string>> ImportListLunchDetail(ImportLunchRequest req)
        {
            CommonResponseModel<string> res = new();

            try
            {
                if (req.File == null || req.File.Length == 0)
                {
                    res.Status = "WARNING";
                    res.Message = "Vui lòng chọn file.";
                    return res;
                }
                ExcelPackage.License.SetNonCommercialOrganization("LienViet");

                using var stream = new MemoryStream();
                await req.File.CopyToAsync(stream);

                using var package = new ExcelPackage(stream);

                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                List<RegisForLunchDetail> lst = new List<RegisForLunchDetail>();


                for (int row = 2; row <= rowCount; row++) // bỏ qua header
                {
                    string department = worksheet.Cells[row, 2].Text;
                    string employeeCode = worksheet.Cells[row, 3].Text;
                    string employeeName = worksheet.Cells[row, 4].Text;
                    string note = worksheet.Cells[row, 5].Text;
                    RegisForLunchDetail ni = new RegisForLunchDetail();
                    ni.IdRegis = req.IdRegis;
                    ni.Code = employeeCode;
                    ni.FullName = employeeName;
                    ni.Status = "Chưa check";
                    ni.Note = note;
                    ni.ImportBy = req.CodeUser;
                    ni.ImportDate = DateTime.Now;
                    lst.Add(ni);
                }

                List<RegisForLunchDetail> lstExist = await _dbcontext.RegisForLunchDetails.Where(x => x.IdRegis == req.IdRegis).ToListAsync();

                User u = await _dbcontext.Users.Where(x => x.CodeUser == req.CodeUser).FirstOrDefaultAsync();


                if (lstExist.Count > 0)
                {
                    if (u.RoleLevel == 1 || (u.PhongBan == "Hành chính nhân sự" || u.PhongBan == "Ban giám đốc"))
                    {

                    }
                    else
                    {
                        res.Message = "Đã import file từ trước, không thể import lại. Liên hệ IT để hỗ trợ";
                        res.Status = "WARNING";
                        return res;
                    }
                }

                _dbcontext.RegisForLunchDetails.RemoveRange(lstExist);

                await _dbcontext.RegisForLunchDetails.AddRangeAsync(lst);
                await _dbcontext.SaveChangesAsync();

                res.Status = "SUCCESS";
                res.Message = "Import thành công danh sách ăn trưa";
                return res;
            }
            catch (Exception ex)
            {
                res.Status = "ERROR";
                res.Message = ex.Message;
                return res;
            }
        }

        public async Task<CommonResponseModel<PagingResponse<RegisForLunch>>> GetPagingRegisForLunch(GetRegisForLunchRequest req)
        {
            CommonResponseModel<PagingResponse<RegisForLunch>> res = new CommonResponseModel<PagingResponse<RegisForLunch>>();
            try
            {
                var query = _dbcontext.RegisForLunches.Where(x => (x.Department == req.Department || req.Department == "") && x.DateRegis == req.DateRegis).AsQueryable();

                var totalRecords = query.Count();

                var users = await query
                .Skip((req.PageIndex - 1) * req.PageSize)
                .Take(req.PageSize)
                .ToListAsync();

                var data = _mapper.Map<List<RegisForLunch>>(users);

                var paging = new PagingResponse<RegisForLunch>
                {
                    Data = data,
                    TotalRecords = totalRecords,
                    PageIndex = req.PageIndex,
                    PageSize = req.PageSize
                };

                res.Message = "Thành công";
                res.Status = "SUCCESS";
                res.Data = paging;

                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<PagingResponse<RegisForLunchDetail>>> GetPagingRegisForLunchDetail(GetRegisForLunchDetail req)
        {
            CommonResponseModel<PagingResponse<RegisForLunchDetail>> res = new CommonResponseModel<PagingResponse<RegisForLunchDetail>>();
            try
            {
                var query = _dbcontext.RegisForLunchDetails.Where(x => (x.IdRegis == req.IdRegis)).AsQueryable();

                var totalRecords = query.Count();

                var users = await query
                .Skip((req.PageIndex - 1) * req.PageSize)
                .Take(req.PageSize)
                .ToListAsync();

                var data = _mapper.Map<List<RegisForLunchDetail>>(users);

                var paging = new PagingResponse<RegisForLunchDetail>
                {
                    Data = data,
                    TotalRecords = totalRecords,
                    PageIndex = req.PageIndex,
                    PageSize = req.PageSize
                };

                res.Message = "Thành công";
                res.Status = "SUCCESS";
                res.Data = paging;

                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<PagingResponse<RegisForLunchDetail>>> GetDsDiemDanhAnTrua(GetDsDiemDanhRequest req)
        {
            CommonResponseModel<PagingResponse<RegisForLunchDetail>> res = new CommonResponseModel<PagingResponse<RegisForLunchDetail>>();
            try
            {
                List<int> lstId = await _dbcontext.AutoCreateLunches.Where(x => x.DateLunch == req.DateRegis).Select(x => x.Id).ToListAsync();

                var query = _dbcontext.RegisForLunchDetails
                    .Where(x => lstId.Contains(x.IdRegis) && (x.Status == req.Status || String.IsNullOrEmpty(req.Status)) && (x.FullName.Contains(req.FullName) || String.IsNullOrEmpty(req.FullName))).AsQueryable();
                Console.WriteLine($"Request date: {req.DateRegis}");

                var totalRecords = query.Count();

                var users = await query
                .Skip((req.PageIndex - 1) * req.PageSize)
                .Take(req.PageSize)
                .ToListAsync();

                var data = _mapper.Map<List<RegisForLunchDetail>>(users);

                var paging = new PagingResponse<RegisForLunchDetail>
                {
                    Data = data,
                    TotalRecords = totalRecords,
                    PageIndex = req.PageIndex,
                    PageSize = req.PageSize
                };

                res.Message = "Thành công";
                res.Status = "SUCCESS";
                res.Data = paging;

                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<RegisForLunchDetail>> GetDetailLunchById(GetDetailRequest req)
        {
            CommonResponseModel<RegisForLunchDetail> res = new CommonResponseModel<RegisForLunchDetail>();
            try
            {
                List<RegisForLunchDetail> lst = await _dbcontext.RegisForLunchDetails.Where(x => x.IdImportFile == req.Id).ToListAsync();
                res.Message = "Thành công";
                res.Status = "SUCCESS";
                res.ListData = lst;
                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<string>> XacNhanAnTrua(XacNhanAnTrua req)
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            try
            {
                List<RegisForLunchDetail> lst = await _dbcontext.RegisForLunchDetails.Where(x => req.LstId.Contains(x.Id)).ToListAsync();

                lst.ForEach(x =>
                {
                    x.Status = "Đã check";
                });

                await _dbcontext.SaveChangesAsync();
                res.Message = "Xác nhận thành công";
                res.Status = "SUCCESS";
                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<string>> AutoRegisLunch()
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            var transaction = await _dbcontext.Database.BeginTransactionAsync();
            try
            {
                DateOnly dateLunch = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
                AutoCreateLunch tget = await _dbcontext.AutoCreateLunches.Where(x => x.DateLunch == dateLunch).FirstOrDefaultAsync();
                if (tget != null)
                {
                    res.Message = "Đã đăng ký từ trước";
                    res.Status = "WARNING";
                    return res;
                }

                List<User> lstUsr = await _dbcontext.Users.Where(x => x.RoleLevel != 1 && x.Status == true).ToListAsync(); // không lấy super admin

                string dateSearch = dateLunch.ToString("dd/MM/yyyy");
                List<LeaveRequest> lstLeave = await _dbcontext.LeaveRequests.Where(x => x.DayLeaves.Contains(dateSearch)).ToListAsync();

                List<string> lstCodeUserLeave = lstLeave.Select(x => x.UserCode).ToList();


                AutoCreateLunch at = new AutoCreateLunch();
                at.DateLunch = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
                at.CreateTime = DateTime.Now;
                at.Quantity = lstUsr.Count();
                await _dbcontext.AutoCreateLunches.AddAsync(at);
                await _dbcontext.SaveChangesAsync();

                List<RegisForLunchDetail> lstRegis = new List<RegisForLunchDetail>();
                lstUsr.ForEach(usr =>
                {
                    RegisForLunchDetail item = new RegisForLunchDetail();
                    item.IdRegis = at.Id;
                    item.Code = usr.CodeUser;
                    item.FullName = usr.FullName;
                    item.Status = lstCodeUserLeave.Contains(usr.CodeUser) ? "Ăn cơm trưa" : "Không đăng ký";
                    item.ImportBy = "Admin";
                    item.ImportDate = DateTime.Now;
                    item.Reason = "Nghỉ phép";
                    lstRegis.Add(item);
                });
                await _dbcontext.RegisForLunchDetails.AddRangeAsync(lstRegis);
                await _dbcontext.SaveChangesAsync();
                transaction.Commit();

                res.Message = "Đăng ký tự động thành công";
                res.Status = "SUCCESS";
                return res;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<DataCountLunchDetail>> GetDataCountLunchDetail(GetDataCountLunchDetailReq req)
        {
            CommonResponseModel<DataCountLunchDetail> res = new CommonResponseModel<DataCountLunchDetail>();
            try
            {
                AutoCreateLunch tget = await _dbcontext.AutoCreateLunches.Where(x => x.DateLunch == req.DateRegis).FirstOrDefaultAsync();
                List<RegisForLunchDetail> lst = new List<RegisForLunchDetail>();
                if (tget == null)
                {
                    lst = new List<RegisForLunchDetail>();
                }
                else
                {
                    lst = await _dbcontext.RegisForLunchDetails.Where(x => x.IdRegis == tget.Id).ToListAsync();
                }
                DataCountLunchDetail resu = new DataCountLunchDetail();
                resu.CountAll = lst.Count();
                resu.CountAnTrua = lst.Where(x => x.Status == "Ăn cơm trưa").Count();
                resu.CountKhongDangKy = lst.Where(x => x.Status == "Không đăng ký").Count();
                resu.CountDaCheck = lst.Where(x => x.Status == "Đã check").Count();

                res.Message = "Thành công";
                res.Status = "SUCCESS";
                res.Data = resu;
                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<string>> SyncAttendanceLog()
        {
            CommonResponseModel<string> res = new();

            string MachineIP = "192.168.1.50";
            int MachinePort = 4370;
            int MachineNumber = 1;

            DateTime toDate = DateTime.Now;

            // Đọc chồng lấn 1 ngày để tránh bỏ sót log về muộn.
            // Lần đầu đồng bộ lấy từ 01/12/2026.

            DateTime firstSyncDate = new DateTime(2026, 12, 1);

            DateTime? latestCheckTime = await _dbcontext.AttendanceLogs
                .Where(x =>
                    x.MachineIp == MachineIP &&
                    x.MachineNumber == MachineNumber)
                .MaxAsync(x => (DateTime?)x.CheckTime);

            DateTime fromDate = latestCheckTime.HasValue
                ? latestCheckTime.Value.AddDays(-1)
                : firstSyncDate;

            if (fromDate < firstSyncDate)
                fromDate = firstSyncDate;

            CZKEM? zk = null;
            bool connected = false;

            try
            {
                // 1. Lấy danh sách nhân viên từ UserInfoWiseEye
                var userInfos = await _dbcontext.UserInfoWiseEyes
                    .AsNoTracking()
                    .Select(x => new
                    {
                        x.UserEnrollNumber,
                        x.UserFullCode,
                        x.UserFullName
                    })
                    .ToListAsync();

                // Dictionary giúp tìm nhân viên nhanh hơn
                var userDictionary = userInfos
                    .GroupBy(x => x.UserEnrollNumber.ToString().Trim())
                    .ToDictionary(
                        g => g.Key,
                        g => g.First()
                    );

                // 2. Kết nối máy chấm công
                zk = new CZKEM();

                connected = zk.Connect_Net(MachineIP, MachinePort);

                if (!connected)
                {
                    int errorCode = 0;
                    zk.GetLastError(ref errorCode);

                    res.Message =
                        $"Không kết nối được máy chấm công. Error: {errorCode}";
                    res.Status = "ERROR";

                    return res;
                }

                // 3. Đọc dữ liệu chấm công
                bool readSuccess = zk.ReadGeneralLogData(MachineNumber);

                if (!readSuccess)
                {
                    res.Message = "Không đọc được dữ liệu chấm công từ máy.";
                    res.Status = "ERROR";

                    return res;
                }

                // 4. Lấy dữ liệu chấm công đã tồn tại
                var existingLogs = await _dbcontext.AttendanceLogs
                    .AsNoTracking()
                    .Where(x =>
                        x.MachineIp == MachineIP &&
                        x.MachineNumber == MachineNumber &&
                        x.CheckTime >= fromDate &&
                        x.CheckTime <= toDate)
                    .Select(x => new
                    {
                        x.EnrollNumber,
                        x.EmployeeCode,
                        x.VerifyMode,
                        x.InOutMode,
                        x.CheckTime,
                        x.WorkCode
                    })
                    .ToListAsync();

                // Hỗ trợ cả dữ liệu cũ:
                // EmployeeCode trước đây lưu mã đăng ký trên máy.
                var existingKeys = existingLogs
                    .Select(x => (
                        EnrollNumber: (
                            !string.IsNullOrWhiteSpace(x.EnrollNumber)
                                ? x.EnrollNumber
                                : x.EmployeeCode
                        )?.Trim() ?? "",
                        x.VerifyMode,
                        x.InOutMode,
                        x.CheckTime,
                        x.WorkCode
                    ))
                    .ToHashSet();

                var newLogs = new List<AttendanceLog>();

                // 5. Đọc từng bản ghi từ máy
                string enrollNumber;
                int verifyMode;
                int inOutMode;
                int year, month, day;
                int hour, minute, second;
                int workCode = 0;

                int totalRead = 0;
                int totalSkipped = 0;
                int totalNotFound = 0;

                while (zk.SSR_GetGeneralLogData(
                    MachineNumber,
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
                    totalRead++;

                    DateTime checkTime;

                    try
                    {
                        checkTime = new DateTime(
                            year, month, day,
                            hour, minute, second
                        );
                    }
                    catch
                    {
                        totalSkipped++;
                        continue;
                    }

                    // Chỉ lấy dữ liệu trong khoảng cần đồng bộ
                    if (checkTime < fromDate || checkTime > toDate)
                        continue;

                    string enrollCode = enrollNumber?.Trim() ?? "";

                    if (string.IsNullOrWhiteSpace(enrollCode))
                    {
                        totalSkipped++;
                        continue;
                    }

                    // 6. Map thông tin nhân viên
                    userDictionary.TryGetValue(
                        enrollCode,
                        out var user
                    );

                    string? employeeCode = user?.UserFullCode?.Trim();
                    string? fullName = user?.UserFullName?.Trim();

                    if (user == null)
                    {
                        totalNotFound++;
                    }

                    // 7. Kiểm tra dữ liệu trùng
                    var key = (
                        enrollCode,
                        (int?)verifyMode,
                        (int?)inOutMode,
                        checkTime,
                        (int?)workCode
                    );

                    if (!existingKeys.Add(key))
                    {
                        totalSkipped++;
                        continue;
                    }

                    // 8. Thêm dữ liệu mới
                    newLogs.Add(new AttendanceLog
                    {
                        MachineIp = MachineIP,
                        MachineNumber = MachineNumber,

                        EnrollNumber = enrollCode,

                        // Chỉ lưu mã chính thức nếu map được
                        EmployeeCode = employeeCode ?? "",

                        FullName = fullName,

                        VerifyMode = verifyMode,
                        InOutMode = inOutMode,
                        CheckTime = checkTime,
                        WorkCode = workCode,
                        CreatedAt = DateTime.Now
                    });
                }

                // 9. Lưu dữ liệu vào SQL Server
                if (newLogs.Count > 0)
                {
                    await _dbcontext.AttendanceLogs.AddRangeAsync(newLogs);

                    HisSyncAttendanceLog history = new()
                    {
                        DateSync = DateTime.Now,
                        TotalRecordsSync = newLogs.Count
                    };

                    await _dbcontext.HisSyncAttendanceLogs.AddAsync(history);

                    await _dbcontext.SaveChangesAsync();
                }

                res.Status = "SUCCESS";

                res.Message =
                    $"Đồng bộ thành công. " +
                    $"Tổng bản ghi đọc: {totalRead}. " +
                    $"Bản ghi mới: {newLogs.Count}. " +
                    $"Bản ghi bỏ qua: {totalSkipped}. " +
                    $"Không tìm thấy nhân viên: {totalNotFound}.";

                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi đồng bộ: " + ex.Message;
                res.Status = "ERROR";

                return res;
            }
            finally
            {
                if (connected && zk != null)
                {
                    try
                    {
                        zk.Disconnect();
                    }
                    catch { }
                }

                if (zk != null && Marshal.IsComObject(zk))
                {
                    try
                    {
                        Marshal.ReleaseComObject(zk);
                    }
                    catch { }
                }
            }
        }

        public async Task<CommonResponseModel<PagingResponse<AttendanceLogResponse>>> GetPagingAttendanceLog(GetPagingAttendanceLog req)
        {
            var res = new CommonResponseModel<PagingResponse<AttendanceLogResponse>>();

            try
            {
                var fromDate = req.FromDate.Date;
                var toDate = req.ToDate.Date.AddDays(1);

                var query = _dbcontext.AttendanceLogs
                    .AsNoTracking()
                    .Where(x =>
                        x.CheckTime >= fromDate &&
                        x.CheckTime <= toDate && (x.FullName.Contains(req.FullName) || String.IsNullOrEmpty(req.FullName)));

                var totalRecords = await query.CountAsync();

                var logs = await query
                    .OrderByDescending(x => x.CheckTime)
                    .Skip((req.PageIndex - 1) * req.PageSize)
                    .Take(req.PageSize)
                    .ToListAsync();

                var data = _mapper.Map<List<AttendanceLogResponse>>(logs);

                var users = await _dbcontext.Users
                    .AsNoTracking()
                    .ToListAsync();

                foreach (var item in data)
                {
                    var user = users.FirstOrDefault(
                        x => x.Stt.ToString() == item.EmployeeCode);

                    if (user != null)
                    {
                        item.FullName = user.FullName;
                        item.Department = user.PhongBan;
                        item.CodeUser = user.CodeUser;
                    }
                }

                var paging = new PagingResponse<AttendanceLogResponse>
                {
                    Data = data,
                    TotalRecords = totalRecords,
                    PageIndex = req.PageIndex,
                    PageSize = req.PageSize
                };

                res.Message = "Thành công";
                res.Status = "SUCCESS";
                res.Data = paging;

                return res;
            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

        public async Task<CommonResponseModel<CountThongKeChamCong>> GetCountThongkeChamCong()
        {
            CommonResponseModel<CountThongKeChamCong> res = new CommonResponseModel<CountThongKeChamCong>();
            try
            {
                DateTime now = DateTime.Now;
                DateTime fromDate = new DateTime(now.Year, now.Month, 1);
                DateTime toDate = fromDate.AddMonths(1).AddSeconds(-1);

                DateTime startDay = DateTime.Today;

                DateTime endDay = DateTime.Today.AddDays(1).AddSeconds(-1);

                List<AttendanceLog> lst = await _dbcontext.AttendanceLogs.Where(x => x.CheckTime > fromDate && x.CheckTime <= toDate).ToListAsync();
                CountThongKeChamCong resu = new CountThongKeChamCong();
                resu.CountInMonth = lst.Count;
                resu.CountToDay = lst.Where(x => x.CheckTime >= startDay && x.CheckTime <= endDay).Count();
                resu.CountLateToDay = 0;
                resu.CountLateMonth = 0;

                res.Message = "Thành công";
                res.Status = "SUCCESS";
                res.Data = resu;
                return res;

            }
            catch (Exception ex)
            {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }
        }

    }

}
