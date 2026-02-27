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
    public class MainCategoryService : ICategoryService
    {
        private readonly AppDbContext appDbContext;
        private readonly IDistributedCache distributedCache;
        private readonly IRepo<Category> repo;
        public MainCategoryService(AppDbContext appDbContext 
            , IDistributedCache distributedCache 
            , IRepo<Category> repo)
        {
            this.appDbContext = appDbContext; 
            this.distributedCache = distributedCache;
            this.repo = repo;
        }

      

        public async Task<object> GetAllCatgorey(int PageNum, int PageSize)
        {
            var AllCategory = await appDbContext.categories.CountAsync();
            var allPages = (int)Math.Ceiling(AllCategory / (double)PageSize);
            var cacheKey = $"Category_Cache_PageSize{PageSize}_PageNum{PageNum}";
            var cacheData = await distributedCache.GetStringAsync(cacheKey);

            List<GetCategory> getCategories;

            if (cacheData != null)
            {
                getCategories = JsonSerializer.Deserialize<List<GetCategory>>(cacheData) ?? new List<GetCategory>();
            }
            else
            {
               var categories = await repo.GetAllData(PageNum, PageSize);
               var CategoryDto = categories.Select(C => new GetCategory
               {
                    Id = C.id,
                    Name = C.name,
                   Description = C.description,
                }).ToList();
                getCategories = CategoryDto;


                var serializedData = JsonSerializer.Serialize(CategoryDto);
                var options = new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(5),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
                };
                await distributedCache.SetStringAsync(cacheKey, serializedData, options);
            }

            var result = new
            {
                MetaData = new
                {
                    page = PageNum,
                    size = PageSize,
                    totalcount = AllCategory,
                    hasnext = PageNum < allPages,
                    hasprev = PageNum > 1
                },
                Data = getCategories
            };

            return result;
        }

        public async Task<GetCategory> getCategoryById(int Id)
        {
           var Category =  await repo.GetSpecificData(Id);
            if (Category == null) return null;
            var CategoryDto = new GetCategory
            {
                Id = Category.id , 
                Name = Category.name ,
                Description = Category.description ,
            };
            return CategoryDto;
        }

        public async Task<Category> PatcheCategory(int id, JsonPatchDocument<Category> document)
        {
           var Category = await repo.GetSpecificData(id);
            if (Category == null) return null;
            var PatchedCategory = await repo.PatchData(id , document);
            return PatchedCategory; 
        }

        public async Task<CategoryActions> UpdateCategory(int id, [FromBody] CategoryActions categoryActions)
        {
            var Category = await repo.GetSpecificData(id);
            Category.name = categoryActions.name;
            Category.description = categoryActions.Description;
            var UpdatedCategory = await repo.UpdateData(id , Category);
            var Result = new CategoryActions
            {
                name = Category.name ,
                Description= Category.description ,
            };
            return Result;
        }

        public async Task<string> DeleteCategory(int id)
        {
            var Category = await repo.GetSpecificData(id);
            if (Category == null) return null;
            await repo.DeleteData(id);
            return $"Category {Category.name} Deleted Successfully ";
        }

        public async Task<CategoryActions> CreateCategory(CategoryActions category)
        {
            var AddedCategory = new Category
            {
                name= category.name ,
                description = category.Description ,
            };
            await repo.AddData(AddedCategory);
            var Result = new CategoryActions
            {
                name = AddedCategory.name ,
                Description = AddedCategory .description ,
            };
            return Result;
        }

       
    }

    }