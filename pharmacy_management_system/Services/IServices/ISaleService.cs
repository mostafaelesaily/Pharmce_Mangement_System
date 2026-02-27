using pharmacy_management_system.Dtos;

namespace pharmacy_management_system.Services.IServices
{
    public interface ISaleService
    {
        Task<object> GetAllSales (int PageNum , int PageSize );
        Task<GetSaleDto> GetSaleById (int Id );
        Task<string> DeleteSale (int Id);
        Task<SaleActionDto> AddSale (SaleActionDto saleAction);
        Task<SaleActionDto> UpdateSale (int id , SaleActionDto saleAction);

    }
}
