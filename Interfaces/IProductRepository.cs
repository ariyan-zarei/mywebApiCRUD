using CRUD.API.Entities;

namespace CRUD.API.Interfaces
{
    public interface IProductRepository:IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetTopAsync(int count);

    }
}
