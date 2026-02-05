// ProjectApp.DataAccess.Memory/Repositories/WarehouseRepositoryMemory.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory.Repositories {
    public class WarehouseRepositoryMemory : RepositoryMemoryBase<Warehouse>, IWarehouseRepository {
        protected override List<Warehouse> Entities => _db.Warehouses;
        public WarehouseRepositoryMemory(MemoryDbContext db) : base(db) { }
    }
}