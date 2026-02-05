// ProjectApp.Console/Helpers/ListPrinters.cs
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Console.Helpers {
    public static class ListPrinters {
        public static void ShowWarehouses(IWarehouseService warehouseSvc, bool showDetails) {
            var warehouses = warehouseSvc.GetAll();
            if (!warehouses.Any()) {
                System.Console.WriteLine("Brak magazynów.");
                return;
            }

            System.Console.WriteLine("\n--- Magazyny ---");
            foreach (var w in warehouses) {
                System.Console.WriteLine($"{w.Id}] {w.Name} (poj. {w.UsedCapacity}/{w.TotalCapacity})");
                if (showDetails) {
                    System.Console.WriteLine($"   Adres: {w.Address}");
                    System.Console.WriteLine($"   Wykorzystanie: {(w.TotalCapacity > 0 ? (w.UsedCapacity / w.TotalCapacity * 100).ToString("F2") : "0")}%");
                }
            }
        }

        public static void ShowProducts(IProductService productSvc) {
            var products = productSvc.GetAll();
            if (!products.Any()) {
                System.Console.WriteLine("Brak produktów.");
                return;
            }

            System.Console.WriteLine("\n--- Produkty ---");
            foreach (var p in products) {
                System.Console.WriteLine($"{p.Id}] {p.Name} | SKU: {p.SKU} | Waga: {p.Weight}kg");
            }
        }

        public static void ShowCustomers(ICustomerService customerSvc) {
            var customers = customerSvc.GetAll();
            if (!customers.Any()) {
                System.Console.WriteLine("Brak klientów.");
                return;
            }

            System.Console.WriteLine("\n--- Klienci ---");
            foreach (var c in customers) {
                System.Console.WriteLine($"{c.Id}] {c.CompanyName} | NIP: {c.NIP} | Email: {c.Email}");
            }
        }

        public static void ShowEmployees(IEmployeeService employeeSvc) {
            var employees = employeeSvc.GetAll();
            if (!employees.Any()) {
                System.Console.WriteLine("Brak pracowników.");
                return;
            }

            System.Console.WriteLine("\n--- Pracownicy ---");
            foreach (var e in employees) {
                var warehouseName = e.Warehouse?.Name ?? "(brak przypisania)";
                System.Console.WriteLine($"{e.Id}] {e.FirstName} {e.LastName} | {e.Position} | Magazyn: {warehouseName}");
            }
        }
    }
}