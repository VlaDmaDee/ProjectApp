// ProjectApp.Console/Helpers/ConsoleHelpers.cs
using System.Globalization;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Console.Helpers {
    public static class ConsoleHelpers {
        public static void Pause() {
            System.Console.WriteLine();
            System.Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować...");
            System.Console.ReadKey(true);
        }

        public static int ReadIndex(string prompt, int count) {
            System.Console.Write(prompt);
            var text = System.Console.ReadLine();

            if (!int.TryParse(text, out int number))
                return -1;

            if (number < 1 || number > count)
                return -1;

            return number - 1;
        }

        public static Guid AddProductAndReturnId(IProductService productSvc) {
            System.Console.Write("Podaj nazwę produktu: ");
            var name = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj SKU: ");
            var sku = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj wagę (kg): ");
            if (!decimal.TryParse(System.Console.ReadLine(), out var weight)) {
                System.Console.WriteLine("Nieprawidłowy format wagi.");
                return Guid.Empty;
            }

            System.Console.Write("Podaj wymiary: ");
            var dimensions = System.Console.ReadLine() ?? string.Empty;

            try {
                var id = productSvc.Create(name, sku, weight, dimensions);
                System.Console.WriteLine("Dodano produkt.");
                return id;
            } catch (Exception ex) {
                System.Console.WriteLine($"Błąd: {ex.Message}");
                return Guid.Empty;
            }
        }

        public static Guid AddCustomerAndReturnId(ICustomerService customerSvc) {
            System.Console.Write("Podaj nazwę firmy: ");
            var companyName = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj adres: ");
            var address = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj NIP: ");
            var nip = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj email: ");
            var email = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj telefon: ");
            var phone = System.Console.ReadLine() ?? string.Empty;

            try {
                var id = customerSvc.Create(companyName, address, nip, email, phone);
                System.Console.WriteLine("Dodano klienta.");
                return id;
            } catch (Exception ex) {
                System.Console.WriteLine($"Błąd: {ex.Message}");
                return Guid.Empty;
            }
        }
    }
}