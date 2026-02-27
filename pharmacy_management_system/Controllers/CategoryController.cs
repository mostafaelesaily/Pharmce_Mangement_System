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
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllCategories(int PageNum , int PageSize)
        {
            var AllCategories = await categoryService.GetAllCatgorey(PageNum , PageSize);
            return Ok(AllCategories);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetOneCategory(int CategoryId) 
        
        {
         var category = await categoryService.getCategoryById(CategoryId);
            if (category == null) return NotFound();
            return Ok(category);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddCategory(CategoryActions category)
        {
           if (!ModelState.IsValid) return BadRequest();    

          var AddedCategory =   await categoryService.CreateCategory(category);
            return Ok($"Category {AddedCategory.name} Added Successfully");
        }
        [HttpPut("[action]")]

        public async Task<IActionResult> UpdateCategory(int id, CategoryActions category) 
        {
         var UpdatedCategory =  await categoryService.UpdateCategory(id, category);
            if (UpdatedCategory == null) { return NotFound(); }
            return Ok(UpdatedCategory);
        }
        [HttpPatch("[action]")]

        public async Task<IActionResult> PatcheCategory(int id , [FromBody] JsonPatchDocument<Category> document) 
        {
          var PatchedCategory = await categoryService.PatcheCategory(id, document);
            if (PatchedCategory == null) { return NotFound(); }
            return Ok(PatchedCategory);
        }

        [HttpDelete("[action]")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var DeletedCategory = await categoryService.DeleteCategory(id);
            if (DeletedCategory == null) return NotFound();
            return Ok(DeletedCategory);
        }
    }
}
