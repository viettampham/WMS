using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using WMS.Models;
using WMS.Models.Request.Department;
using WMS.Models.Response.Common;
using WMS.Services.impl;
using Department = WMS.Models.Department;

namespace WMS.Services.Service
{
    public class CategoryService : ICategory
    {
        private readonly LienVietStorageContext _context;
        public CategoryService (LienVietStorageContext context)
        {
            _context = context;
        }
        public async Task<CommonResponseModel<string>> CreateDepartment(CreateDepartmentRequest req)
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            try {
                Department tg = await _context.Departments.Where(x => x.DepartmentName == req.DepartmentName).FirstOrDefaultAsync();
                if (tg != null) {
                    res.Message = "Đã tồn tại phòng ban này, kiểm tra lại";
                    res.Status = "WARNING";
                    return res;
                }

                Department newi = new Models.Department();
                newi.DepartmentName = req.DepartmentName;
                newi.Note = req.Note;
                await _context.Departments.AddAsync(newi);
                await _context.SaveChangesAsync();

                res.Message = "Thêm phòng ban mới thành công";
                res.Status = "SUCCESS";
                return res;
            }
            catch (Exception ex) {
                res.Message = "Lỗi " + ex.Message;
                res.Status = "ERROR";
                return res;
            }            
        }

        public async Task<CommonResponseModel<string>> DeleteDepartment(int Id)
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            try {
                Department tg = await _context.Departments.Where(x => x.Id == Id).FirstOrDefaultAsync();
                if (tg == null) {
                    res.Message = "Không tìm thấy thông tin phòng ban";
                    res.Status = "ERROR";
                    return res;
                }
                _context.Departments.Remove(tg);
                await _context.SaveChangesAsync();
                res.Message = "Xóa phòng ban thành công";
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

        public async Task<CommonResponseModel<string>> EditDepartment(EditDepartmentRequest req)
        {
            CommonResponseModel<string> res = new CommonResponseModel<string>();
            try {
                Department tg = await _context.Departments.Where(x => x.Id == req.Id).FirstOrDefaultAsync();
                if (tg == null) {
                    res.Message = "Không tìm thấy thông tin phòng ban";
                    res.Status = "ERROR";
                    return res;
                }

                tg.DepartmentName = req.DepartmentName;
                tg.Note = req.Note;

                await _context.SaveChangesAsync();

                res.Message = "Cập nhật thông tin phòng ban thành công";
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

        public async Task<CommonResponseModel<Models.Department>> GetAllDepartment()
        {
            CommonResponseModel<Department> res = new CommonResponseModel<Department>();
            try {
                List<Department> lst = await _context.Departments.ToListAsync();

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
    }
}
