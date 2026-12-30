using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WMS.Models.Request.Department;
using WMS.Services.impl;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategory _category;
        public CategoryController(ICategory category) { 
            _category = category;
        }

        [HttpPost("create-department")]
        public async Task<IActionResult> CreateDepartment(CreateDepartmentRequest req) { 
            var res = await _category.CreateDepartment(req);
            return Ok(res);
        }

        [HttpPost("edit-department")]
        public async Task<IActionResult> EdirDepartment(EditDepartmentRequest req) {
            var res = await _category.EditDepartment(req);
            return Ok(res);
        }

        [HttpDelete("delete-department")]
        public async Task<IActionResult> DeleteDepartment(int id) { 
            var res = await _category.DeleteDepartment(id);
            return Ok(res);
        }

        [HttpGet("get-all-department")]
        public async Task<IActionResult> GetAll() {
            var res = await _category.GetAllDepartment();
            return Ok(res);
        }
    }
}
