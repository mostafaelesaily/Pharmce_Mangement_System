using Microsoft.AspNetCore.JsonPatch;

namespace pharmacy_management_system.Repoes.IRepoes
{
    public interface IRepo<T> where T : class 
    {
        Task<List<T>> GetAllData(int PageNum , int PageSize);
        Task<T> GetSpecificData(int id);

        Task<T> AddData (T data);

        Task<T> UpdateData (int id,T data);

        Task<T> PatchData (int id,JsonPatchDocument<T> data);

        Task<T> DeleteData (int id);
        
    }
}
