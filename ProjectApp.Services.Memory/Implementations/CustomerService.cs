// ProjectApp.Services.Memory/CustomerService.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class CustomerService : ICustomerService {
        private readonly ICustomerRepository _customers;
        private readonly IUnitOfWork _uow;

        public CustomerService(ICustomerRepository customers, IUnitOfWork uow) {
            _customers = customers;
            _uow = uow;
        }

        public Guid Create(string companyName, string address, string nip, string email, string phone) {
            if (string.IsNullOrWhiteSpace(companyName))
                throw new ArgumentException("Nazwa firmy jest wymagana.", nameof(companyName));

            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Adres jest wymagany.", nameof(address));

            if (string.IsNullOrWhiteSpace(nip))
                throw new ArgumentException("NIP jest wymagany.", nameof(nip));

            // Sprawdzenie duplikatu NIP
            if (_customers.Query().Any(c => c.NIP.Equals(nip.Trim(), StringComparison.OrdinalIgnoreCase) && c.IsActive))
                throw new InvalidOperationException("Klient z takim NIP ju¿ istnieje.");

            var customer = new Customer {
                CompanyName = companyName.Trim(),
                Address = address.Trim(),
                NIP = nip.Trim(),
                Email = email?.Trim() ?? "",
                Phone = phone?.Trim() ?? "",
                IsActive = true
            };

            _customers.Add(customer);
            _uow.SaveChanges();
            return customer.Id;
        }

        public Customer? Get(Guid id) => _customers.Get(id);

        public IReadOnlyList<Customer> GetAll() => _customers.Query()
            .Where(c => c.IsActive)
            .OrderBy(c => c.CompanyName)
            .ToList();

        public IReadOnlyList<Customer> Search(string? companyNameFragment) {
            var q = _customers.Query().Where(c => c.IsActive);

            if (!string.IsNullOrWhiteSpace(companyNameFragment)) {
                q = q.Where(c => c.CompanyName.Contains(companyNameFragment, StringComparison.OrdinalIgnoreCase));
            }

            return q.OrderBy(c => c.CompanyName).ToList();
        }

        public bool UpdateCompanyName(Guid id, string newCompanyName) {
            if (string.IsNullOrWhiteSpace(newCompanyName))
                return false;

            var customer = _customers.Get(id);
            if (customer is null || !customer.IsActive)
                return false;

            var trimmed = newCompanyName.Trim();

            customer.CompanyName = trimmed;
            _uow.SaveChanges();
            return true;
        }

        public bool UpdateAddress(Guid id, string newAddress) {
            if (string.IsNullOrWhiteSpace(newAddress))
                return false;

            var customer = _customers.Get(id);
            if (customer is null || !customer.IsActive)
                return false;

            customer.Address = newAddress.Trim();
            _uow.SaveChanges();
            return true;
        }

        public bool Delete(Guid id) {
            var customer = _customers.Get(id);
            if (customer is null)
                return false;

            // Zamiast fizycznego usuniecia, deaktywujemy
            customer.IsActive = false;
            _uow.SaveChanges();
            return true;
        }

        public bool Update(Guid id, string companyName, string address, string nip, string email, string phone) {
            var customer = _customers.Get(id);
            if (customer is null || !customer.IsActive) return false;

            // Aktualizacja
            customer.CompanyName = companyName;
            customer.Address = address;
            customer.NIP = nip;
            customer.Email = email;
            customer.Phone = phone;

            _uow.SaveChanges();
            return true;
        }
    }
}