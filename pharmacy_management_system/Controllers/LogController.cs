using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using pharmacy_management_system.Data.Models;
using pharmacy_management_system.Dtos;
using pharmacy_management_system.Services.IServices;

namespace pharmacy_management_system.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogController : ControllerBase
    {
        private readonly ILogService service;
        public LogController(ILogService service)
        {
            this.service = service;
        }

        [HttpGet("[action]")]

        public async Task<IActionResult> GetAllLogs(int PageNum , int PageSize)
        {
            var AllLogs =  await service.GetAllLogs(PageNum, PageSize);
            return Ok(AllLogs);
        }
        [HttpGet("[action]")]

        public async Task<IActionResult> GetLog (int LogId)
        {
            var Log = await service.GetLogById(LogId);
            if (Log == null) return NotFound();
            return Ok(Log);
        }
        [HttpPost]
        public async Task<IActionResult> AddLog(LogsActionDto logsActionDto)
        {
            if (!ModelState.IsValid) return BadRequest();
            var Log =  await service.AddLog(logsActionDto);
            return Ok(Log);
        }
        [HttpPut("[action]")]
        public async Task<IActionResult> UpdateLog(int id , LogsActionDto logsActionDto)
        {
            if (!ModelState.IsValid) return BadRequest();
            var Log = await service.UpdateLog(id, logsActionDto);
            if (Log == null) return NotFound();
            return Ok(Log);
        }
        [HttpPatch("[action]")]
        public async Task<IActionResult> PatchLog(int id,JsonPatchDocument<Log> document)
        {
            if (!ModelState.IsValid) return BadRequest();
            var PatchedLog = await service.PatchLog(id, document);
            if (PatchedLog == null) return NotFound();
            return Ok(PatchedLog);
        }
        [HttpDelete("[action]")]
        public async Task<IActionResult> DeleteLog(int id)
        {
            var Log = await service.DeleteLog(id);
            if (Log == null) return NotFound();
            return Ok(Log);
        }
    }
}
