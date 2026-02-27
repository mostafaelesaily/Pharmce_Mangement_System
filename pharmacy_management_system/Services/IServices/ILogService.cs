using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using pharmacy_management_system.Data.Models;
using pharmacy_management_system.Dtos;

namespace pharmacy_management_system.Services.IServices
{
    public interface ILogService
    {
        Task<object> GetAllLogs(int PageNum , int PageSize);
        Task<GetLogsDto> GetLogById( int LogId);
        Task<LogsActionDto> AddLog(LogsActionDto actionDto);
        Task<LogsActionDto> UpdateLog ( int id,LogsActionDto actionDto);
        Task<Log> PatchLog (int id , [FromBody] JsonPatchDocument<Log> actionDto);
        Task<string> DeleteLog(int id );

    }
}
