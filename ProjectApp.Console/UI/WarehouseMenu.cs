// ProjectApp.Console/UI/WarehouseMenu.cs
using ProjectApp.Console.Helpers;
using ProjectApp.ServiceAbstractions;
using System.Text;

namespace ProjectApp.Console.UI {
    public class WarehouseMenu {
        private readonly IWarehouseService _warehouseSvc;

        public WarehouseMenu(IWarehouseService warehouseSvc) {
            _warehouseSvc = warehouseSvc;
        }

        public void Run() {
            while (true) {
                System.Console.OutputEncoding = Encoding.UTF8;
                System.Console.InputEncoding = Encoding.UTF8;
                System.Console.Clear();
                System.Console.WriteLine("=== MAGAZYNY ===");
                var warehouses = _warehouseSvc.GetAll().ToList();

                if (!warehouses.Any()) {
                    System.Console.WriteLine("Brak magazynów.");
                } else {
                    for (int i = 0; i < warehouses.Count; i++) {
                        var w = warehouses[i];
                        System.Console.WriteLine($"{i + 1}) {w.Name} (poj. {w.UsedCapacity}/{w.TotalCapacity})");
                    }
                }

                System.Console.WriteLine();
                System.Console.WriteLine("1) Wejdź w szczegóły wybranego magazynu");
                System.Console.WriteLine("2) Dodaj nowy magazyn");
                System.Console.WriteLine("3) Wyszukaj magazyn po nazwie");
                System.Console.WriteLine("0) Powrót");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        if (!warehouses.Any()) {
                            System.Console.WriteLine("Brak magazynów.");
                            ConsoleHelpers.Pause();
                        } else {
                            int idx = ConsoleHelpers.ReadIndex($"Podaj numer magazynu (1..{warehouses.Count}): ", warehouses.Count);
                            if (idx < 0) {
                                System.Console.WriteLine("Nieprawidłowy numer.");
                                ConsoleHelpers.Pause();
                            } else {
                                var warehouseId = warehouses[idx].Id;
                                WarehouseDetailsMenu(warehouseId);
                            }
                        }
                        break;
                    case '2':
                        AddWarehouse();
                        ConsoleHelpers.Pause();
                        break;
                    case '3':
                        SearchWarehouse();
                        ConsoleHelpers.Pause();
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

        private void AddWarehouse() {
            System.Console.Write("Podaj nazwę magazynu: ");
            var name = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj adres: ");
            var address = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj całkowitą pojemność: ");
            if (!decimal.TryParse(System.Console.ReadLine(), out var capacity)) {
                System.Console.WriteLine("Nieprawidłowy format pojemności.");
                return;
            }

            try {
                _warehouseSvc.Create(name, address, capacity);
                System.Console.WriteLine("Dodano magazyn.");
            } catch (Exception ex) {
                System.Console.WriteLine($"Błąd: {ex.Message}");
            }
        }

        private void SearchWarehouse() {
            System.Console.Write("Podaj fragment nazwy do wyszukania: ");
            var fragment = System.Console.ReadLine();

            var results = _warehouseSvc.Search(fragment);
            if (!results.Any()) {
                System.Console.WriteLine("Nie znaleziono magazynów.");
                return;
            }

            System.Console.WriteLine("\n--- Wyniki wyszukiwania ---");
            foreach (var w in results) {
                System.Console.WriteLine($"{w.Name} | {w.Address} | Pojemność: {w.UsedCapacity}/{w.TotalCapacity}");
            }
        }

        private void WarehouseDetailsMenu(Guid warehouseId) {
            while (true) {
                var warehouse = _warehouseSvc.Get(warehouseId);
                if (warehouse is null) {
                    System.Console.WriteLine("Magazyn nie istnieje.");
                    ConsoleHelpers.Pause();
                    return;
                }

                System.Console.Clear();
                System.Console.WriteLine($"=== MAGAZYN: {warehouse.Name} ===");
                System.Console.WriteLine($"Adres: {warehouse.Address}");
                System.Console.WriteLine($"Pojemność: {warehouse.UsedCapacity}/{warehouse.TotalCapacity}");
                System.Console.WriteLine($"Wykorzystanie: {(warehouse.TotalCapacity > 0 ? (warehouse.UsedCapacity / warehouse.TotalCapacity * 100).ToString("F2") : "0")}%");
                System.Console.WriteLine();
                System.Console.WriteLine("1) Zmień nazwę");
                System.Console.WriteLine("2) Zmień adres");
                System.Console.WriteLine("3) Aktualizuj pojemność");
                System.Console.WriteLine("4) Usuń (deaktywuj)");
                System.Console.WriteLine("0) Powrót");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        System.Console.Write("Podaj nową nazwę: ");
                        var newName = System.Console.ReadLine() ?? string.Empty;
                        if (_warehouseSvc.Rename(warehouseId, newName))
                            System.Console.WriteLine("Nazwa została zmieniona.");
                        else
                            System.Console.WriteLine("Nie udało się zmienić nazwy.");
                        ConsoleHelpers.Pause();
                        break;
                    case '2':
                        System.Console.Write("Podaj nowy adres: ");
                        var newAddress = System.Console.ReadLine() ?? string.Empty;
                        if (_warehouseSvc.UpdateAddress(warehouseId, newAddress))
                            System.Console.WriteLine("Adres został zmieniony.");
                        else
                            System.Console.WriteLine("Nie udało się zmienić adresu.");
                        ConsoleHelpers.Pause();
                        break;
                    case '3':
                        System.Console.Write("Podaj nową całkowitą pojemność: ");
                        if (!decimal.TryParse(System.Console.ReadLine(), out var totalCapacity)) {
                            System.Console.WriteLine("Nieprawidłowy format pojemności.");
                            ConsoleHelpers.Pause();
                            break;
                        }
                        System.Console.Write("Podaj używaną pojemność: ");
                        if (!decimal.TryParse(System.Console.ReadLine(), out var usedCapacity)) {
                            System.Console.WriteLine("Nieprawidłowy format pojemności.");
                            ConsoleHelpers.Pause();
                            break;
                        }
                        if (_warehouseSvc.UpdateCapacity(warehouseId, totalCapacity, usedCapacity))
                            System.Console.WriteLine("Pojemność została zaktualizowana.");
                        else
                            System.Console.WriteLine("Nie udało się zaktualizować pojemności.");
                        ConsoleHelpers.Pause();
                        break;
                    case '4':
                        if (_warehouseSvc.Delete(warehouseId))
                            System.Console.WriteLine("Magazyn został deaktywowany.");
                        else
                            System.Console.WriteLine("Nie udało się deaktywować magazynu.");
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