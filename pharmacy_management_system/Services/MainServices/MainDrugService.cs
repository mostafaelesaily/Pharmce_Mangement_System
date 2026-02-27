using System.Text.Json;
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
    public class MainDrugService : IDrugService
    {
        private readonly AppDbContext context;
        private readonly IDistributedCache cache;
        private readonly IRepo<Drugs> repo;
        private readonly ILogService logService;

        public MainDrugService(AppDbContext context
            , IDistributedCache cache,
              IRepo<Drugs> Repo,
              ILogService logService
            )
        {
            this.context = context;
            this.cache = cache;
            this.repo = Repo;
            this.logService = logService;
        }

      
        public async Task<object> GetAllDrugs(int PageNum, int PageSize)
        {

            var AllDrugs = await context.Drugs.CountAsync();
            var AllPages = (int)Math.Ceiling(AllDrugs / (double)PageSize);
            var CacheKey = $"Drugs_Cache_PageSize{PageSize}_PageNum{PageNum}";
            var CacheData = await cache.GetStringAsync(CacheKey);
            List<GetDrugsDto> DrugsDtos;

            if (CacheData != null)
            {
                DrugsDtos = JsonSerializer.Deserialize<List<GetDrugsDto>>(CacheData) ?? new List<GetDrugsDto>();
            }
            else
            {
                var Drugs = await repo.GetAllData(PageNum, PageSize);
                DrugsDtos = Drugs.Select(l => new GetDrugsDto
                {
                    Id = l.id , 
                    Name = l.name ,
                    Description = l.description ,
                    CategoryId = l.CategoryId , 
                    Price = l.price ,
                    Stock = l.Stock ,
                    ImagePath = l.ImagePath ,
                    CreatedAt = l.CreatedAt,
                    UpdatedAt = l.UpdatedAt,
                    ExpireDate = l.ExpireDate ,
                }).ToList();
                var SerializeData = JsonSerializer.Serialize(DrugsDtos);
                var options = new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(5),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
                };
                await cache.SetStringAsync(CacheKey, SerializeData, options);
            }
            var Result = new
            {
                MetaData = new
                {
                    page = PageNum,
                    size = PageSize,
                    TotalCount = AllDrugs,
                    hasnext = PageNum < AllPages,
                    hasprev = PageNum > 1
                },
                Data = DrugsDtos
            };
            return Result;
        }

        public async Task<GetDrugsDto> GetDrugById(int id)
        {
            var Drug =  await repo.GetSpecificData(id);
            if (Drug == null) return null;
            var DrugDto = new GetDrugsDto
            {
                Id = Drug.id,
                Name = Drug.name,
                Description = Drug.description,
                CategoryId = Drug.CategoryId,
                Price = Drug.price,
                Stock = Drug.Stock,
                ImagePath = Drug.ImagePath,
                CreatedAt = Drug.CreatedAt,
                UpdatedAt = Drug.UpdatedAt,
                ExpireDate = Drug.ExpireDate,
            };
            return DrugDto;
        }
        public async Task<DrugsActionDto> AddDrug([FromForm] DrugsActionDto actionDto
            , IFormFile? file ,
            string userId
            )
        {
            if (file == null || file.Length == 0) throw new ArgumentNullException(nameof(file));
            string FolderPath = 
                Path.Combine(Directory.GetCurrentDirectory()
                , "wwwroot", "uploads", "DrugsPhotos");
            string FileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            Directory.CreateDirectory(FolderPath);
            string FilePath = Path.Combine(FolderPath, FileName);

            using (var Stream = new FileStream(FilePath , FileMode.Create)) 
            {
             await file.CopyToAsync(Stream);
            }
            var AddedDrug = new Drugs
            {
                name = actionDto.name , 
                description = actionDto.Description ,
                price = actionDto.Price ,
                Stock = actionDto.Stock ,
                CategoryId = actionDto.CategoryId ,
                ImagePath = FilePath ,
                CreatedAt = DateTime.UtcNow ,
                UpdatedAt = actionDto.UpdatedAt ,
                ExpireDate = actionDto.ExpireDate ,
            };
            await repo.AddData(AddedDrug);
            var LogDto = new LogsActionDto
            {
                userId = userId,
                Action = "Add Drug",
                Detailes = $"Add Drug . Drug Id : {AddedDrug.id} , " +
                $"Drug Name :   {AddedDrug.name} ",
                DateTime = DateTime.UtcNow ,
            };
            await logService.AddLog(LogDto);
            var Result = new DrugsActionDto
            {
                name = AddedDrug.name ,
                Description = AddedDrug.description,
                Price = AddedDrug.price ,
                ImagePath = FilePath ,
                Stock = AddedDrug.Stock , 
                CategoryId = AddedDrug.CategoryId ,
                UpdatedAt = DateTime.UtcNow ,
                ExpireDate= AddedDrug.ExpireDate ,
            };

            return Result;
        }

        public async Task<DrugsActionDto> UpdateDrug(DrugsActionDto actionDto, IFormFile? file, int DrugId, string userId)
        {
            var drug = await repo.GetSpecificData(DrugId);
            if (drug == null) return null;

            if (file != null && file.Length > 0)
            {
                if (!string.IsNullOrEmpty(drug.ImagePath) && File.Exists(drug.ImagePath))
                {
                    File.Delete(drug.ImagePath);
                }

                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "DrugsPhotos");
                Directory.CreateDirectory(folderPath);

                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                drug.ImagePath = filePath;
            }

            drug.name = actionDto.name;
            drug.description = actionDto.Description;
            drug.price = actionDto.Price;
            drug.Stock = actionDto.Stock;
            drug.CategoryId = actionDto.CategoryId;
            drug.UpdatedAt = DateTime.UtcNow;
            drug.ExpireDate = actionDto.ExpireDate;

            var updatedDrug = await repo.UpdateData(DrugId, drug);

            var logDto = new LogsActionDto
            {
                userId = userId,
                Action = "Update Drug",
                Detailes = $"Updated Drug. Id: {updatedDrug.id}, Name: {updatedDrug.name}",
                DateTime = DateTime.UtcNow
            };

            await logService.AddLog(logDto);

            var result = new DrugsActionDto
            {
                name = updatedDrug.name,
                Description = updatedDrug.description,
                Price = updatedDrug.price,
                Stock = updatedDrug.Stock,
                CategoryId = updatedDrug.CategoryId,
                ImagePath = updatedDrug.ImagePath,
                UpdatedAt = updatedDrug.UpdatedAt,
                ExpireDate = updatedDrug.ExpireDate
            };

            return result;
        }

        public async Task<string> DeleteDrug(int DrugId, string userId)
        {
            var Drug = await repo.DeleteData(DrugId);
            if (Drug == null) return null;

            var logDto = new LogsActionDto
            {
                userId = userId,
                Action = "Delete Drug",
                Detailes = $"Deleted Drug. Id: {Drug.id}, Name: {Drug.name}",
                DateTime = DateTime.UtcNow
            };

            await logService.AddLog(logDto);

            return $"Drug : {Drug.name} Deleted Successfully";
        }
    }
} 