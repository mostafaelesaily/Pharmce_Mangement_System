using Microsoft.AspNetCore.Mvc;
using pharmacy_management_system.Dtos;
using pharmacy_management_system.Services.IServices;

namespace pharmacy_management_system.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SaleController : ControllerBase
    {
        private readonly ISaleService saleService;

        public SaleController(ISaleService saleService)
        {
            this.saleService = saleService;
        }

        // POST: api/Sale/Add
        [HttpPost("[action]")]
        public async Task<IActionResult> Add(SaleActionDto saleAction)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await saleService.AddSale(saleAction);
            return Ok(result);
        }

        // GET: api/Sale/GetAll?pageNum=1&pageSize=10
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAll(
            int pageNum = 1,
            int pageSize = 10)
        {
            var result = await saleService.GetAllSales(pageNum, pageSize);
            return Ok(result);
        }

        // GET: api/Sale/GetById/5
        [HttpGet("[action]/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sale = await saleService.GetSaleById(id);
            if (sale == null)
                return NotFound($"Sale with id {id} not found");

            return Ok(sale);
        }

        // PUT: api/Sale/Update/5
        [HttpPut("[action]/{id:int}")]
        public async Task<IActionResult> Update(int id, SaleActionDto saleAction)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await saleService.UpdateSale(id, saleAction);
            if (result == null)
                return NotFound($"Sale with id {id} not found");

            return Ok(result);
        }

        // DELETE: api/Sale/Delete/5
        [HttpDelete("[action]/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await saleService.DeleteSale(id);
            if (result == null)
                return NotFound($"Sale with id {id} not found");

            return Ok(result);
        }
    }
}