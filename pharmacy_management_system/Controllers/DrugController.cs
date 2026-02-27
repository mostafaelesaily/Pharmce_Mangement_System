using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pharmacy_management_system.Dtos;
using pharmacy_management_system.Services.IServices;

namespace pharmacy_management_system.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DrugController : ControllerBase
    {
        private readonly IDrugService _drugService;

        public DrugController(IDrugService drugService)
        {
            _drugService = drugService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int pageNum = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _drugService.GetAllDrugs(pageNum, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var drug = await _drugService.GetDrugById(id);
            if (drug == null) return NotFound("Drug Not Found");
            return Ok(drug);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Add([FromForm] DrugsActionDto actionDto, IFormFile file)
        {
            var userId = User.FindFirst("id")?.Value ?? "0";
            var result = await _drugService.AddDrug(actionDto, file, userId);
            return Ok(result);
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> Update(int id, [FromForm] DrugsActionDto actionDto, IFormFile? file)
        {
            var userId = User.FindFirst("id")?.Value ?? "0";
            var result = await _drugService.UpdateDrug(actionDto, file, id, userId);
            if (result == null) return NotFound("Drug Not Found");
            return Ok(result);
        }

        [HttpDelete("[action]")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirst("id")?.Value ?? "0";
            var result = await _drugService.DeleteDrug(id, userId);
            if (result == null) return NotFound("Drug Not Found");
            return Ok(result);
        }
    }
}