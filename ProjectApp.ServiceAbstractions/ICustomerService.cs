// ProjectApp.ServiceAbstractions/ICustomerService.cs
using ProjectApp.DataModel;

namespace ProjectApp.ServiceAbstractions {
    public interface ICustomerService {
        Guid Create(string companyName, string address, string nip, string email, string phone);
        Customer? Get(Guid id);
        IReadOnlyList<Customer> GetAll();
        IReadOnlyList<Customer> Search(string? companyNameFragment);
        bool UpdateCompanyName(Guid id, string newCompanyName);
        bool UpdateAddress(Guid id, string newAddress);
        bool Delete(Guid id);

        bool Update(Guid id, string companyName, string address, string nip, string email, string phone);
    }
}