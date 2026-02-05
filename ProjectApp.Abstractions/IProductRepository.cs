// ProjectApp.Abstractions/IProductRepository.cs
using ProjectApp.DataModel;

namespace ProjectApp.Abstractions {
    public interface IProductRepository {
        IQueryable<Product> Query();
        Product? Get(Guid id);
        void Add(Product entity);
        void Remove(Product entity);
    }
}