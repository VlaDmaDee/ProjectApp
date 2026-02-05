// ProjectApp.ServiceAbstractions/IProductService.cs
using ProjectApp.DataModel;

namespace ProjectApp.ServiceAbstractions {
    public interface IProductService {
        Guid Create(string name, string sku, decimal weight, string dimensions);
        Product? Get(Guid id);
        IReadOnlyList<Product> GetAll();
        IReadOnlyList<Product> Search(string? nameFragment);
        bool Rename(Guid id, string newName);
        bool UpdateSku(Guid id, string newSku);
        bool Delete(Guid id);

        bool Update(Guid id, string name, string sku, decimal weight, string dimensions);
    }
}