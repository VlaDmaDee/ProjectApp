// ProjectApp.Abstractions/IOrderItemRepository.cs
using ProjectApp.DataModel;

namespace ProjectApp.Abstractions {
    public interface IOrderItemRepository {
        IQueryable<OrderItem> Query();
        OrderItem? Get(Guid id);
        void Add(OrderItem entity);
        void Remove(OrderItem entity);
    }
}