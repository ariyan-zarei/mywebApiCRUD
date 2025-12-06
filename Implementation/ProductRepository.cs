using CRUD.API.Entities;
using CRUD.API.Interfaces;
using CRUD.API.Data;


namespace CRUD.API.Implementation
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }
        public Task<IEnumerable<Product>> GetTopAsync(int count)
        {
            throw new NotImplementedException();
        }
    }
}
