// ProjectApp.ServiceAbstractions/IWarehouseService.cs
using ProjectApp.DataModel;

namespace ProjectApp.ServiceAbstractions {
    public interface IWarehouseService {
        Guid Create(string name, string address, decimal totalCapacity);
        Warehouse? Get(Guid id);
        IReadOnlyList<Warehouse> GetAll();
        IReadOnlyList<Warehouse> Search(string? nameFragment);
        bool Rename(Guid id, string newName);
        bool UpdateAddress(Guid id, string newAddress);
        bool UpdateCapacity(Guid id, decimal totalCapacity, decimal usedCapacity);
        bool Delete(Guid id);
    }
}