// ProjectApp.DataModel/Customer.cs
namespace ProjectApp.DataModel {
    public class Customer {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string CompanyName { get; set; } = "";
        public string Address { get; set; } = "";
        public string NIP { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public bool IsActive { get; set; } = true;

        public ICollection<Order> Orders { get; } = new List<Order>();
    }
}