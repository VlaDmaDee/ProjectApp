// ProjectApp.Abstractions/IStockLevelRepository.cs
using ProjectApp.DataModel;

namespace ProjectApp.Abstractions {
    public interface IStockLevelRepository {
        IQueryable<StockLevel> Query();
        StockLevel? Get(Guid id);
        void Add(StockLevel entity);
        void Remove(StockLevel entity);
    }
}