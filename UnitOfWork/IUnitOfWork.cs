using CRUD.API.Interfaces;

namespace CRUD.API.UnitOfWork
{
    public interface IUnitOfWork:IDisposable
    {
        IProductRepository Products { get; }
        Task<int> CommitAsync();
    }
}
