using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WMS.Models.Request.Audit;
using WMS.Services.impl;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditController : ControllerBase
    {
        private readonly IAuditService _auditService;
        public AuditController(IAuditService auditService)
        {
            _auditService = auditService;
        }

        [HttpPost("get-audit")]
        public async Task<IActionResult> GetAudit(GetAuditRequest req) {
            var res = await _auditService.GetAudit(req);
            return Ok(res);
        }

        [HttpPost("create-audit")]
        public async Task<IActionResult> CreateAudit(CreateAuditRequest req) {
            var res = await _auditService.CreateAudit(req);
            return Ok(res);
        }

        [HttpDelete("delete-audit{id}")]
        public async Task<IActionResult> DeleteAudit(int id) {
            var res = await _auditService.DeleteAudit(id);
            return Ok(res);
        }

        [HttpGet("get-all-operationstandard")]
        public async Task<IActionResult> GetOperationStandard() {
            var res = await _auditService.GetOperation();
            return Ok(res);
        }

        [HttpGet("get-detechissue")]
        public async Task<IActionResult> GetDetechIssue(int id) {
            var res = await _auditService.GetDetechByOps(id);
            return Ok(res);
        }

        [HttpGet("get-assignee")]
        public async Task<IActionResult> GetAllAssignee() {
            var res = await _auditService.GetAssignee();
            return Ok(res);
        }

        [HttpPost("create-audit-detail")]
        public async Task<IActionResult> CreateAuditDetail(CreateAuditDetailRequest req) {
            var res = await _auditService.CreateAuditDetail(req);
            return Ok(res);
        }

        [HttpPost("create-audit-detail-daily")]
        public async Task<IActionResult> CreateAuditDetailDaily(CreateAuditDetailRequest req)
        {
            var res = await _auditService.CreateAuditDetailDaily(req);
            return Ok(res);
        }

        [HttpPost("get-audit-detail")]
        public async Task<IActionResult> GetAuditDetail(GetAuditDetailRequest req) {
            var res = await _auditService.GetAuditDetail(req);
            return Ok(res);
        }

        [HttpGet("get-location")]
        public async Task<IActionResult> GetLocation() {
            var res = await _auditService.GetLocation();
            return Ok(res);
        }

        [HttpGet("get-auditdetail-by-id")]
        public async Task<IActionResult> GetAuditDetailByID(int id) {
            var res = await _auditService.GetAuditDetailByID(id);
            return Ok(res);
        }

        [HttpPost("add-image-after")]
        public async Task<IActionResult> AddImageAfter(AddImageToAuditDetail req) {
            var res = await _auditService.AddImageAfterToAuditDetail(req);
            return Ok(res);
        }

        [HttpPost("get-audit-owner")]
        public async Task<IActionResult> GetAuditOwner(GetAuditOwner req) {
            var res = await _auditService.GetAuditOwner(req);
            return Ok(res);
        }

        [HttpPost("phancong")]
        public async Task<IActionResult> PhanCong(PhanCong req) {
            var res = await _auditService.PhanCongTask(req);
            return Ok(res);
        }

        [HttpGet("get-ctpat-criteria")]
        public async Task<IActionResult> GetCtpatCriteria() {
            var res = await _auditService.GetCtpatCriteria();
            return Ok(res);
        }

        [HttpPost("add-document-ctpat")]
        public async Task<IActionResult> AddDocumentCtpat(AddCtpatDocumentRequest req) {
            var res = await _auditService.AddCtpatDocument(req);
            return Ok(res);
        }

        [HttpPost("search-document")]
        public async Task<IActionResult> SearchDoc(SearchDocument req){
            var res = await _auditService.SearchhDocument(req);
            return Ok(res);
        }

        [HttpPost("update-document")]
        public async Task<IActionResult> EditDocument(EditCtpatDocument req) {
            var res = await _auditService.EditDocumentCtpat(req);
            return Ok(res);
        }

        [HttpDelete("delete-document")]
        public async Task<IActionResult> DeleteDoc(int id) {
            var res = await _auditService.DeleteDocpat(id);
            return Ok(res);
        }

        [HttpGet("download-document")]
        public async Task<IActionResult> DownloadFile([FromQuery] string pathDocument)
        {
            var result = await _auditService.DownloadFile(pathDocument);

            var fileName = Path.GetFileName(pathDocument);

            return File(
                result.Data,
                "application/octet-stream",
                fileName);
        }
    }
}
