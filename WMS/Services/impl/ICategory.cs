using WMS.Models;
using WMS.Models.Request.Department;
using WMS.Models.Response.Common;

namespace WMS.Services.impl
{
    public interface ICategory
    {
        Task<CommonResponseModel<Department>> GetAllDepartment();
        Task<CommonResponseModel<string>> CreateDepartment(CreateDepartmentRequest req);
        Task<CommonResponseModel<string>> EditDepartment(EditDepartmentRequest req);
        Task<CommonResponseModel<string>> DeleteDepartment(int Id);
    }
}
