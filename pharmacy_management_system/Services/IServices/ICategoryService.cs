using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using pharmacy_management_system.Data.Models;
using pharmacy_management_system.Dtos;

namespace pharmacy_management_system.Services.IServices
{
    public interface ICategoryService
    {
        Task<object> GetAllCatgorey(int PageNum , int PageSize);
        Task<GetCategory> getCategoryById(int Id);

        Task<CategoryActions> CreateCategory(CategoryActions categoryActions);
        Task<CategoryActions> UpdateCategory(int id, CategoryActions categoryActions );

        Task<Category> PatcheCategory (int id , [FromBody] JsonPatchDocument<Category> document );

        Task<string> DeleteCategory (int id );  
    }
}
