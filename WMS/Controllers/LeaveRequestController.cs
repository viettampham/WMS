using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WMS.Models.Request.LeaveRequest;
using WMS.Models.Request.Notification;
using WMS.Services.impl;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveRequestController : ControllerBase
    {
        private ILeaveRequest _leaveRequest;
        public LeaveRequestController(ILeaveRequest leaveRequest)
        {
            _leaveRequest = leaveRequest;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateLeaveRequest(CreateLeaveRequest req) {
            var res = await _leaveRequest.CreateleaveRequest(req);
            return Ok(res);
        }

        [HttpPost("get-list")]
        public async Task<IActionResult> GetDS(GetLeaveRequest req) {
            var res = await _leaveRequest.GetLeave(req);
            return Ok(res);
        }

        [HttpGet("get-leavetype")]
        public async Task<IActionResult> getleaveType()
        {
            var res = await _leaveRequest.GetTypes();
            return Ok(res);
        }

        [HttpGet("get-leave-by-code")]
        public async Task<IActionResult> GetLeaveByCode(string code) {
            var res = await _leaveRequest.GetLeaveByCode(code);
            return Ok(res);
        }

        [HttpPost("phat-hanh-don")]
        public async Task<IActionResult> PhatHanhDon(PhatHanhDon req) {
            var res = await _leaveRequest.PhatHanhDon(req);
            return Ok(res);
        }

        [HttpGet("get-assigne-pending")]
        public async Task<IActionResult> GetpendingAsignee(string codeuser) {
            var res = await _leaveRequest.GetPendingAsigneeByCurrentStep(codeuser);
            return Ok(res);
        }

        [HttpPost("get-ds-leaves")]
        public async Task<IActionResult> GetDsleave(GetpaingLeaveRequets req) {
            var res = await _leaveRequest.GetDSLeave(req);
            return Ok(res);
        }

        [HttpPost("get-pending-currentstep")]
        public async Task<IActionResult> GetPendingCurrentStep(GetpaingLeaveApprovePending req) {
            var res = await _leaveRequest.GetDsPendingApproveByCodeUser(req);
            return Ok(res);
        }


        [HttpPost("xac-nhan-don")]
        public async Task<IActionResult> XacNhanDon(XacNhanDonRequest req) {
            var res = await _leaveRequest.XacNhanDon(req);
            return Ok(res);
        }

        [HttpPost("reject-leave")]
        public async Task<IActionResult> RejectLeave(RejectLeaveRequets req) {
            var res = await _leaveRequest.RejectLeave(req);
            return Ok(res);
        }

        [HttpPost("approve-leave")]
        public async Task<IActionResult> ApproveLeave(XacNhanDonRequest req) {
            var res = await _leaveRequest.ApproveLeave(req);
            return Ok(res);
        }

        [HttpPost("report-leave")]
        public async Task<IActionResult> ReportLeave(GetReportLeave req) {
            var res = await _leaveRequest.ReportLeave(req);
            return Ok(res);
        }

        [HttpPost("export-report-leave")]
        public async Task<IActionResult> ExportReportLeave(GetReportLeave req)
        {
            var fileBytes = await _leaveRequest.ExportReportLeave(req);

            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BaoCaoNghiPhep_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        [HttpPost("manager-reject-leave")]
        public async Task<IActionResult> managerRejectleave(RejectLeaveRequets req) {
            var res = await _leaveRequest.ManagerRejectLeave(req);
            return Ok(res);
        }

        [HttpGet("get-infor-leave-user")]
        public async Task<IActionResult> GetInforLeaveUser(string code) {
            var res = await _leaveRequest.GetInfoLeaveUser(code);
            return Ok(res);
        }

        [HttpGet("get-count-menu-tiep-nhan")]
        public async Task<IActionResult> GetCountMenuTiepNhan() {
            var res = await _leaveRequest.GetCountMenuTiepNhan();
            return Ok(res);
        }

        [HttpPost("get-list-tiep-nhan")]
        public async Task<IActionResult> GetListTiepNhan(GetTiepNhanRequest req) {
            var res = await _leaveRequest.GetListTiepNhan(req);
            return Ok(res);
        }

        [HttpGet("get-assignee-depart")]
        public async Task<IActionResult> GetAssigneDepart(string codeuser) {
            var res = await _leaveRequest.GetAssigneDepart(codeuser);
            return Ok(res);
        }

        [HttpPost("tiep-nhan-don")]
        public async Task<IActionResult> TiepNhanDon(TiepNhanDonRequest req) {
            var res = await _leaveRequest.TiepNhanDon(req);
            return Ok(res);
        }

        [HttpGet("export-word/{codeleave}")]
        public async Task<IActionResult> ExportWord(string codeleave)
        {
            var fileBytes = await _leaveRequest.ExportDonNghiPhepToWord(codeleave);

            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                $"DonNghiPhep_{codeleave}.docx");
        }

        [HttpPost("cancle-leaver-request")]
        public async Task<IActionResult> CancelLeaveRequest(HuyTiepNhanDon req) {
            var res = await _leaveRequest.CancelLeaveRequest(req);
            return Ok(res);
        }

        [HttpGet("get-notification")]
        public async Task<IActionResult> GetNotification(string codeuser) {
            var res = await _leaveRequest.GetNotification(codeuser);
            return Ok(res);
        }

        [HttpPost("mark-read")]
        public async Task<IActionResult> MarkRead(ClearNotification req) {
            var res = await _leaveRequest.ClearIsReadNotification(req);
            return Ok(res);
        }

        [HttpGet("get-ds-notification")]
        public async Task<IActionResult> GetDsNotification(string codeuser) {
            var res = await _leaveRequest.GetDsNotification(codeuser);
            return Ok(res);
        }

        [HttpGet("mark-notification-reader")]
        public async Task<IActionResult> MarkNotificationReader(int id) {
            var res = await _leaveRequest.MarkNotificationRead(id);
            return Ok(res);
        }
    }
}
