// ProjectApp.ServiceAbstractions/IStockLevelService.cs
using ProjectApp.DataModel;

namespace ProjectApp.ServiceAbstractions {
    public interface IStockLevelService {
        Guid CreateStockLevel(Guid warehouseId, Guid productId, string location, int minStockLevel);
        StockLevel? Get(Guid id);
        IReadOnlyList<StockLevel> GetAll();
        IReadOnlyList<StockLevel> GetByWarehouse(Guid warehouseId);
        IReadOnlyList<StockLevel> GetByProduct(Guid productId);
        bool UpdateQuantity(Guid stockLevelId, int quantityOnHand);
        bool UpdateReservedQuantity(Guid stockLevelId, int reservedQuantity);
        bool UpdateLocation(Guid stockLevelId, string newLocation);
        bool Delete(Guid id);

        void DecreaseStock(Guid productId, int quantity);
    }
}