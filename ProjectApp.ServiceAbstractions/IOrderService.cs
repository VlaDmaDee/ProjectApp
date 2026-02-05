// ProjectApp.ServiceAbstractions/IOrderService.cs
using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;

namespace ProjectApp.ServiceAbstractions {
    public interface IOrderService {
        Guid CreateOrder(Guid customerId, string shippingAddress);
        Order? Get(Guid id);
        IReadOnlyList<Order> GetAll();
        IReadOnlyList<Order> GetByCustomer(Guid customerId);
        IReadOnlyList<Order> GetByStatus(OrderStatus status);
        bool AddOrderItem(Guid orderId, Guid productId, int quantity, decimal unitPrice);
        bool UpdateStatus(Guid orderId, OrderStatus newStatus);
        bool UpdateTotalValue(Guid orderId, decimal totalValue);
        bool Delete(Guid id);
    }
}