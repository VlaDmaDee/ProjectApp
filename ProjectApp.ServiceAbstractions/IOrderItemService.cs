// ProjectApp.ServiceAbstractions/IOrderItemService.cs
using ProjectApp.DataModel;

namespace ProjectApp.ServiceAbstractions {
    public interface IOrderItemService {
        OrderItem? Get(Guid id);
        IReadOnlyList<OrderItem> GetAll();
        IReadOnlyList<OrderItem> GetByOrder(Guid orderId);
        IReadOnlyList<OrderItem> GetByProduct(Guid productId);
        bool UpdateQuantity(Guid orderItemId, int newQuantity);
        bool UpdateUnitPrice(Guid orderItemId, decimal newUnitPrice);
        bool Delete(Guid id);
        decimal CalculateTotalValue(Guid orderId);
    }
}