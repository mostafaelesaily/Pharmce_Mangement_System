using Microsoft.AspNetCore.Mvc;
using pharmacy_management_system.Dtos;

namespace pharmacy_management_system.Services.IServices
{
    public interface IDrugService
    {
        Task<object> GetAllDrugs(int PageNum , int PageSize);
        Task<GetDrugsDto> GetDrugById (int Id);
        Task<DrugsActionDto> AddDrug ([FromForm]DrugsActionDto actionDto , IFormFile? file , string userId );
        Task<DrugsActionDto> UpdateDrug([FromForm] DrugsActionDto actionDto, IFormFile? file, int DrugId, string userId);
        Task<string> DeleteDrug (int DrugId, string userId);

    }
}
