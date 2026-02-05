// ProjectApp.Abstractions/IOrderRepository.cs
using ProjectApp.DataModel;

namespace ProjectApp.Abstractions {
    public interface IOrderRepository {
        IQueryable<Order> Query();
        Order? Get(Guid id);
        void Add(Order entity);
        void Remove(Order entity);
    }
}