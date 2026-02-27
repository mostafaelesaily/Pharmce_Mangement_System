using System.Text.Json;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using pharmacy_management_system.Data;
using pharmacy_management_system.Data.Models;
using pharmacy_management_system.Dtos;
using pharmacy_management_system.Repoes.IRepoes;
using pharmacy_management_system.Services.IServices;

namespace pharmacy_management_system.Services.MainServices
{
    public class MainLogService : ILogService
    {
        private readonly AppDbContext context; 
        private readonly IRepo<Log> repo;
        private readonly IDistributedCache cache;
        public MainLogService(AppDbContext context ,
            IRepo<Log> repo 
            , IDistributedCache cache)
        {
            this.context = context;
            this.repo = repo;
            this.cache = cache;
        }

       

        public async Task<object> GetAllLogs(int PageNum, int PageSize)
        {
            var AllLogs = await context.logs.CountAsync();
            var AllPages = (int) Math.Ceiling(AllLogs / (double) PageSize);
            var CacheKey = $"Logs_Cache_PageSize{PageSize}_PageNum{PageNum}";
            var CacheData = await cache.GetStringAsync(CacheKey);
            List<GetLogsDto> LogsDtos; 

            if (CacheData != null) 
            {
             LogsDtos = JsonSerializer.Deserialize<List<GetLogsDto>> (CacheData) ?? new List<GetLogsDto>();
            }
            else
            {
            var Logs = await repo.GetAllData(PageNum, PageSize);
            LogsDtos = Logs.Select(l => new GetLogsDto
                {
                  id = l.id,
                  userId = l.userId,
                  Action = l.Action,
                  Detailes = l.Detailes,
                  DateTime = l.DateTime,
                }).ToList();
            var SerializeData = JsonSerializer.Serialize(LogsDtos);
                var options = new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(5),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
                };
             await cache.SetStringAsync(CacheKey, SerializeData , options);
            }
            var Result = new
            {
                MetaData = new
                {
                    page = PageNum,
                    size = PageSize,
                    TotalCount = AllLogs,
                    hasnext = PageNum < AllPages,
                    hasprev = PageNum > 1
                },
                Data = LogsDtos 
            };
            return Result;
        }

        public async Task<GetLogsDto> GetLogById(int LogId)
        {
            var Log = await repo.GetSpecificData(LogId);
            if (Log == null) return null;
            var LogDto = new GetLogsDto
            {
                id= Log.id,
                userId = Log.userId,
                Action = Log.Action,
                Detailes = Log.Detailes,
                DateTime = Log.DateTime,
            };
            return LogDto;
        }

        public async Task<LogsActionDto> AddLog(LogsActionDto actionDto)
        {
            var LogEntity = new Log
            {
                userId = actionDto.userId,
                Action = actionDto.Action,
                Detailes = actionDto.Detailes,
                DateTime = actionDto.DateTime,
            };
            var AddedLog = await repo.AddData(LogEntity);
            var Result = new LogsActionDto
            {
                userId = AddedLog.userId,
                Action = actionDto.Action,
                Detailes = actionDto.Detailes,
                DateTime = actionDto.DateTime,
            };
            return Result;
        }

        public async Task<LogsActionDto> UpdateLog(int id, LogsActionDto actionDto)
        {
            var existingLog = await repo.GetSpecificData(id);
            if (existingLog == null)
                return null;

            existingLog.Action = actionDto.Action;
            existingLog.Detailes = actionDto.Detailes;
            existingLog.DateTime = actionDto.DateTime;


            var updatedLog = await repo.UpdateData(id, existingLog);

            return new LogsActionDto
            {
                userId = updatedLog.userId,
                Action = updatedLog.Action,
                Detailes = updatedLog.Detailes,
                DateTime = updatedLog.DateTime
            };
        }


        public async Task<string> DeleteLog(int id)
        {
          var DeletedLog = await repo.DeleteData(id);
            if (DeletedLog == null) return null;
            return "Log Deleted Successfully";
        }

        public async Task<Log> PatchLog(int id, [FromBody] JsonPatchDocument<Log> LogEntity)
        {
           var Log = await repo.GetSpecificData(id);
            if (Log == null) return null;
         
           var PatchedLog =  await repo.PatchData(id, LogEntity);
            return PatchedLog;
        }
    }
}
