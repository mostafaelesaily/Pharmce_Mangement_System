using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using pharmacy_management_system.Data;
using pharmacy_management_system.Data.Models;
using pharmacy_management_system.Dtos;
using pharmacy_management_system.Repoes.IRepoes;
using pharmacy_management_system.Services.IServices;

namespace pharmacy_management_system.Services.MainServices
{
    public class MainSaleService : ISaleService
    {
        private readonly AppDbContext appDbContext;
        private readonly IDistributedCache cache;
        private readonly IRepo<Sale> repo;
        public MainSaleService(AppDbContext appDbContext ,
            IDistributedCache cache , IRepo<Sale> repo)
        {
            this.appDbContext = appDbContext;
            this.cache = cache;
            this.repo = repo;
        }

        public async Task<SaleActionDto> AddSale(SaleActionDto saleAction)
        {
            var AddedSale = new Sale
            {
             UserId = saleAction.UserId,
             Status = saleAction.Status,
             SaleItems = new List<SaleItem>()
            };
            decimal TotalAmount = 0;
            foreach(var sale in saleAction.SaleItems)
            {
                var ItemTotal = sale.Quantity * sale.Price;
                TotalAmount += ItemTotal;
                AddedSale.SaleItems.Add(new SaleItem
                {
                    saleId = sale.saleId , 
                    DrugId = sale.DrugId ,
                    Price = sale.Price  ,
                    Quantity = sale.Quantity ,
                }
                );
            }
            AddedSale.TotalAmount = TotalAmount;
            await repo.AddData( AddedSale );
            var Result = new SaleActionDto
            {
                UserId = AddedSale.UserId ,
                Status = AddedSale.Status ,
                TotalAmount = AddedSale.TotalAmount,
            };
            return Result;
        }

        public async Task<string> DeleteSale(int Id)
        {
           var Sale = await appDbContext.sales.Include
                (x => x.SaleItems).
                FirstOrDefaultAsync
                (x => x.Id == Id);
            if (Sale == null) return null;
            if (Sale.SaleItems.Any())
                appDbContext.saleItems.RemoveRange(Sale.SaleItems);
             appDbContext.sales.Remove(Sale);
            await appDbContext.SaveChangesAsync();
            return $"Sale with id :  {Sale.Id} Removed Successfully ! ";
        }

        public async Task<object> GetAllSales(int PageNum, int PageSize)
        {
            var AllSales = appDbContext.sales.Count();
            var AllPages = (int)Math.Ceiling(AllSales / (double)PageSize);
            var CacheKey = $"Sale_PageNum : {PageNum} PageSize : {PageSize}";
            var CacheData = await cache.GetStringAsync(CacheKey) ;
            List<GetSaleDto> saleDtos;

            if (CacheData != null)
            {
                saleDtos = JsonSerializer.Deserialize<List<GetSaleDto>>(CacheData) ?? new List<GetSaleDto>();
            }
            else {
                var sales = await repo.GetAllData(PageNum, PageSize);

                 saleDtos = sales.Select(x => new GetSaleDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    TotalAmount = x.TotalAmount,
                    Status = x.Status,
                    SaleItems = x.SaleItems.Select(y => new GetSalesItemDto
                    {
                        Id = y.Id,
                        saleId = y.saleId,
                        DrugId = y.DrugId,
                        Price = y.Price,
                        Quantity = y.Quantity,
                    }).ToList()
                }).ToList();
                var SerlizeData = JsonSerializer.Serialize(saleDtos);

                var options = new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(5),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
                };
                await cache.SetStringAsync(CacheKey, SerlizeData,options);
            }

            var Result = new
            {
                MetaData = new
                {
                    page = PageNum,
                    size = PageSize,
                    totalcount = AllSales,
                    hasnext = PageNum < AllPages,
                    hasprev = PageNum > 1
                },
                Data = saleDtos 
            };

            return Result;

        }

        public async Task<GetSaleDto> GetSaleById(int Id)
        {
            var Sale = await repo.GetSpecificData(Id);
            if (Sale == null) return null;
            var SaleDto = new GetSaleDto
            {
                Id = Sale.Id,
                UserId = Sale.UserId,
                Status = Sale.Status,
                TotalAmount = Sale.TotalAmount,
                SaleItems = Sale.SaleItems.Select(x => new GetSalesItemDto
                {
                  Id = x.Id,
                  saleId = x.saleId,
                  DrugId = x.DrugId,
                  Price = x.Price,
                  Quantity = x.Quantity,
                }).ToList(),
            };
            return SaleDto;
        }

        public async Task<SaleActionDto> UpdateSale(int id, SaleActionDto saleAction)
        {
            var Sale =  await appDbContext.sales.Include
                (x => x.SaleItems)
                .FirstOrDefaultAsync(x =>  x.Id == id);
            if (Sale == null) return null;

            Sale.UserId = saleAction.UserId;
            Sale.Status = saleAction.Status;
            appDbContext.Remove(Sale.SaleItems);
            decimal TotalAmount = 0;
            Sale.SaleItems = new List<SaleItem>();

            foreach(var _sale in saleAction.SaleItems)
            {
                var Itemtotal = _sale.Price * _sale.Quantity;
                TotalAmount += Itemtotal;

                Sale.SaleItems.Add( new SaleItem
                {
                   saleId = _sale.saleId,
                   DrugId = _sale.DrugId,
                   Price = _sale.Price,
                   Quantity = _sale.Quantity,
                });
            }
            Sale.TotalAmount = TotalAmount;

            await appDbContext.SaveChangesAsync();

            var Result = new SaleActionDto
            {
                UserId = Sale.UserId,
                Status = Sale.Status,
                TotalAmount = TotalAmount,
            };
            return Result;
        }
    }
}
