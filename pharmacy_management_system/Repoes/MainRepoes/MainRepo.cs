using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using pharmacy_management_system.Data;
using pharmacy_management_system.Repoes.IRepoes;

namespace pharmacy_management_system.Repoes.MainRepoes
{
    public class MainRepo<T> : IRepo<T> where T : class
    {
        private readonly AppDbContext appDbContext;
        private readonly DbSet<T> dbSet;

        public MainRepo(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
            this.dbSet = appDbContext.Set<T>();
        }

        public async Task<List<T>> GetAllData(int PageNum, int PageSize)
        {
            return await dbSet
                .Skip((PageNum - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<T?> GetSpecificData(int id)
        {
            return await dbSet.FindAsync(id);
        }

        public async Task<T> AddData(T data)
        {
            await dbSet.AddAsync(data);
            await appDbContext.SaveChangesAsync();
            return data;
        }

        public async Task<T?> UpdateData(int id, T data)
        {
            var item = await dbSet.FindAsync(id);
            if (item == null) return null;

            appDbContext.Entry(item).CurrentValues.SetValues(data);
            await appDbContext.SaveChangesAsync();
            return item;
        }

        public async Task<T> PatchData(int id, JsonPatchDocument<T> data)
        {
            var item = await dbSet.FindAsync(id);
            if (item == null) return null;
            data.ApplyTo(item);
            await appDbContext.SaveChangesAsync();
            return item;

        }
        public async Task<T?> DeleteData(int id)
        {
            var item = await dbSet.FindAsync(id);
            if (item == null) return null;

            dbSet.Remove(item);
            await appDbContext.SaveChangesAsync();
            return item;
        }
    }
}
