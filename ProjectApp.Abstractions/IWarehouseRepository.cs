// ProjectApp.Abstractions/IWarehouseRepository.cs
using ProjectApp.DataModel;

namespace ProjectApp.Abstractions {
    public interface IWarehouseRepository {
        IQueryable<Warehouse> Query();
        Warehouse? Get(Guid id);
        void Add(Warehouse entity);
        void Remove(Warehouse entity);
    }
}