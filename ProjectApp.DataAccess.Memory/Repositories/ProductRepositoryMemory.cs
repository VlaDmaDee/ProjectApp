// ProjectApp.DataAccess.Memory/Repositories/ProductRepositoryMemory.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory.Repositories {
    public class ProductRepositoryMemory : RepositoryMemoryBase<Product>, IProductRepository {
        protected override List<Product> Entities => _db.Products;
        public ProductRepositoryMemory(MemoryDbContext db) : base(db) { }
    }
}