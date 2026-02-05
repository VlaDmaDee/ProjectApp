// ProjectApp.Console/UI/ProductMenu.cs
using ProjectApp.Console.Helpers;
using ProjectApp.ServiceAbstractions;
using System.Text;

namespace ProjectApp.Console.UI {
    public class ProductMenu {
        private readonly IProductService _productSvc;

        public ProductMenu(IProductService productSvc) {
            _productSvc = productSvc;
        }

        public void Run() {
            while (true) {
                System.Console.OutputEncoding = Encoding.UTF8;
                System.Console.InputEncoding = Encoding.UTF8;
                System.Console.Clear();
                System.Console.WriteLine("=== PRODUKTY ===");
                System.Console.WriteLine("1) Pokaż wszystkie produkty");
                System.Console.WriteLine("2) Dodaj nowy produkt");
                System.Console.WriteLine("3) Wyszukaj produkt");
                System.Console.WriteLine("4) Szczegóły produktu / edycja");
                System.Console.WriteLine("0) Powrót");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        ShowAllProducts();
                        ConsoleHelpers.Pause();
                        break;
                    case '2':
                        ConsoleHelpers.AddProductAndReturnId(_productSvc);
                        ConsoleHelpers.Pause();
                        break;
                    case '3':
                        SearchProducts();
                        ConsoleHelpers.Pause();
                        break;
                    case '4':
                        ProductDetailsMenu();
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

        private void ShowAllProducts() {
            var products = _productSvc.GetAll().ToList();
            if (!products.Any()) {
                System.Console.WriteLine("Brak produktów.");
                return;
            }

            System.Console.WriteLine("\n--- Produkty ---");
            for (int i = 0; i < products.Count; i++) {
                var p = products[i];
                System.Console.WriteLine($"{i + 1}) {p.Name} | SKU: {p.SKU} | Waga: {p.Weight}kg");
            }
        }

        private void SearchProducts() {
            System.Console.Write("Podaj fragment nazwy do wyszukania: ");
            var fragment = System.Console.ReadLine();

            var results = _productSvc.Search(fragment);
            if (!results.Any()) {
                System.Console.WriteLine("Nie znaleziono produktów.");
                return;
            }

            System.Console.WriteLine("\n--- Wyniki wyszukiwania ---");
            foreach (var p in results) {
                System.Console.WriteLine($"{p.Name} | SKU: {p.SKU} | Waga: {p.Weight}kg | Wymiary: {p.Dimensions}");
            }
        }

        private void ProductDetailsMenu() {
            var products = _productSvc.GetAll().ToList();
            if (!products.Any()) {
                System.Console.WriteLine("Brak produktów.");
                ConsoleHelpers.Pause();
                return;
            }

            System.Console.WriteLine("\n--- Produkty ---");
            for (int i = 0; i < products.Count; i++) {
                var p = products[i];
                System.Console.WriteLine($"{i + 1}) {p.Name} | SKU: {p.SKU}");
            }

            int idx = ConsoleHelpers.ReadIndex($"Wybierz numer produktu (1..{products.Count}): ", products.Count);
            if (idx < 0) {
                System.Console.WriteLine("Nieprawidłowy numer.");
                ConsoleHelpers.Pause();
                return;
            }

            var productId = products[idx].Id;
            ProductDetailsInner(productId);
        }

        private void ProductDetailsInner(Guid productId) {
            while (true) {
                var product = _productSvc.Get(productId);
                if (product is null) {
                    System.Console.WriteLine("Produkt nie istnieje.");
                    ConsoleHelpers.Pause();
                    return;
                }

                System.Console.Clear();
                System.Console.WriteLine($"=== PRODUKT: {product.Name} ===");
                System.Console.WriteLine($"SKU: {product.SKU}");
                System.Console.WriteLine($"Waga: {product.Weight} kg");
                System.Console.WriteLine($"Wymiary: {product.Dimensions}");
                System.Console.WriteLine($"Opis: {product.Description}");
                System.Console.WriteLine();
                System.Console.WriteLine("1) Zmień nazwę");
                System.Console.WriteLine("2) Zmień SKU");
                System.Console.WriteLine("3) Usuń (deaktywuj)");
                System.Console.WriteLine("0) Powrót");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        System.Console.Write("Podaj nową nazwę: ");
                        var newName = System.Console.ReadLine() ?? string.Empty;
                        if (_productSvc.Rename(productId, newName))
                            System.Console.WriteLine("Nazwa została zmieniona.");
                        else
                            System.Console.WriteLine("Nie udało się zmienić nazwy.");
                        ConsoleHelpers.Pause();
                        break;
                    case '2':
                        System.Console.Write("Podaj nowe SKU: ");
                        var newSku = System.Console.ReadLine() ?? string.Empty;
                        if (_productSvc.UpdateSku(productId, newSku))
                            System.Console.WriteLine("SKU zostało zmienione.");
                        else
                            System.Console.WriteLine("Nie udało się zmienić SKU.");
                        ConsoleHelpers.Pause();
                        break;
                    case '3':
                        if (_productSvc.Delete(productId))
                            System.Console.WriteLine("Produkt został deaktywowany.");
                        else
                            System.Console.WriteLine("Nie udało się deaktywować produktu.");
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