// ProjectApp.Console/UI/CustomerMenu.cs
using ProjectApp.Console.Helpers;
using ProjectApp.ServiceAbstractions;
using System.Text;

namespace ProjectApp.Console.UI {
    public class CustomerMenu {
        private readonly ICustomerService _customerSvc;

        public CustomerMenu(ICustomerService customerSvc) {
            _customerSvc = customerSvc;
        }

        public void Run() {
            while (true) {
                System.Console.OutputEncoding = Encoding.UTF8;
                System.Console.InputEncoding = Encoding.UTF8;
                System.Console.Clear();
                System.Console.WriteLine("=== KLIENCI ===");
                System.Console.WriteLine("1) Pokaż wszystkich klientów");
                System.Console.WriteLine("2) Dodaj nowego klienta");
                System.Console.WriteLine("3) Wyszukaj klienta");
                System.Console.WriteLine("4) Szczegóły klienta / edycja");
                System.Console.WriteLine("0) Powrót");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        ShowAllCustomers();
                        ConsoleHelpers.Pause();
                        break;
                    case '2':
                        ConsoleHelpers.AddCustomerAndReturnId(_customerSvc);
                        ConsoleHelpers.Pause();
                        break;
                    case '3':
                        SearchCustomers();
                        ConsoleHelpers.Pause();
                        break;
                    case '4':
                        CustomerDetailsMenu();
                        break;
                    case '0':
                        return;
                    default:
                        System.Console.WriteLine("Nieznana opcja.");
                        ConsoleHelpers.Pause();
                        break;
                }
            }
        }

        private void ShowAllCustomers() {
            var customers = _customerSvc.GetAll().ToList();
            if (!customers.Any()) {
                System.Console.WriteLine("Brak klientów.");
                return;
            }

            System.Console.WriteLine("\n--- Klienci ---");
            for (int i = 0; i < customers.Count; i++) {
                var c = customers[i];
                System.Console.WriteLine($"{i + 1}) {c.CompanyName} | NIP: {c.NIP}");
            }
        }

        private void SearchCustomers() {
            System.Console.Write("Podaj fragment nazwy firmy do wyszukania: ");
            var fragment = System.Console.ReadLine();

            var results = _customerSvc.Search(fragment);
            if (!results.Any()) {
                System.Console.WriteLine("Nie znaleziono klientów.");
                return;
            }

            System.Console.WriteLine("\n--- Wyniki wyszukiwania ---");
            foreach (var c in results) {
                System.Console.WriteLine($"{c.CompanyName} | NIP: {c.NIP} | Email: {c.Email}");
            }
        }

        private void CustomerDetailsMenu() {
            var customers = _customerSvc.GetAll().ToList();
            if (!customers.Any()) {
                System.Console.WriteLine("Brak klientów.");
                ConsoleHelpers.Pause();
                return;
            }

            System.Console.WriteLine("\n--- Klienci ---");
            for (int i = 0; i < customers.Count; i++) {
                var c = customers[i];
                System.Console.WriteLine($"{i + 1}) {c.CompanyName} | NIP: {c.NIP}");
            }

            int idx = ConsoleHelpers.ReadIndex($"Wybierz numer klienta (1..{customers.Count}): ", customers.Count);
            if (idx < 0) {
                System.Console.WriteLine("Nieprawidłowy numer.");
                ConsoleHelpers.Pause();
                return;
            }

            var customerId = customers[idx].Id;
            CustomerDetailsInner(customerId);
        }

        private void CustomerDetailsInner(Guid customerId) {
            while (true) {
                var customer = _customerSvc.Get(customerId);
                if (customer is null) {
                    System.Console.WriteLine("Klient nie istnieje.");
                    ConsoleHelpers.Pause();
                    return;
                }

                System.Console.Clear();
                System.Console.WriteLine($"=== KLIENT: {customer.CompanyName} ===");
                System.Console.WriteLine($"NIP: {customer.NIP}");
                System.Console.WriteLine($"Adres: {customer.Address}");
                System.Console.WriteLine($"Email: {customer.Email}");
                System.Console.WriteLine($"Telefon: {customer.Phone}");
                System.Console.WriteLine();
                System.Console.WriteLine("1) Zmień nazwę firmy");
                System.Console.WriteLine("2) Zmień adres");
                System.Console.WriteLine("3) Usuń (deaktywuj)");
                System.Console.WriteLine("0) Powrót");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        System.Console.Write("Podaj nową nazwę firmy: ");
                        var newName = System.Console.ReadLine() ?? string.Empty;
                        if (_customerSvc.UpdateCompanyName(customerId, newName))
                            System.Console.WriteLine("Nazwa firmy została zmieniona.");
                        else
                            System.Console.WriteLine("Nie udało się zmienić nazwy firmy.");
                        ConsoleHelpers.Pause();
                        break;
                    case '2':
                        System.Console.Write("Podaj nowy adres: ");
                        var newAddress = System.Console.ReadLine() ?? string.Empty;
                        if (_customerSvc.UpdateAddress(customerId, newAddress))
                            System.Console.WriteLine("Adres został zmieniony.");
                        else
                            System.Console.WriteLine("Nie udało się zmienić adresu.");
                        ConsoleHelpers.Pause();
                        break;
                    case '3':
                        if (_customerSvc.Delete(customerId))
                            System.Console.WriteLine("Klient został deaktywowany.");
                        else
                            System.Console.WriteLine("Nie udało się deaktywować klienta.");
                        ConsoleHelpers.Pause();
                        return;
                    case '0':
                        return;
                    default:
                        System.Console.WriteLine("Nieznana opcja.");
                        ConsoleHelpers.Pause();
                        break;
                }
            }
        }
    }
}