// ProjectApp.DataAccess.Memory/Repositories/StockLevelRepositoryMemory.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory.Repositories {
    public class StockLevelRepositoryMemory : RepositoryMemoryBase<StockLevel>, IStockLevelRepository {
        protected override List<StockLevel> Entities => _db.StockLevels;
        public StockLevelRepositoryMemory(MemoryDbContext db) : base(db) { }
    }
}