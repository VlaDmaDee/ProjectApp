// ProjectApp.Abstractions/ICustomerRepository.cs
using ProjectApp.DataModel;

namespace ProjectApp.Abstractions {
    public interface ICustomerRepository {
        IQueryable<Customer> Query();
        Customer? Get(Guid id);
        void Add(Customer entity);
        void Remove(Customer entity);
    }
}