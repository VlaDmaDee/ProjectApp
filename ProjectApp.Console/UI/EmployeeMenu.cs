// ProjectApp.Console/UI/EmployeeMenu.cs
using ProjectApp.Console.Helpers;
using ProjectApp.ServiceAbstractions;
using System.Text;

namespace ProjectApp.Console.UI {
    public class EmployeeMenu {
        private readonly IEmployeeService _employeeSvc;
        private readonly IWarehouseService _warehouseSvc;

        public EmployeeMenu(IEmployeeService employeeSvc, IWarehouseService warehouseSvc) {
            _employeeSvc = employeeSvc;
            _warehouseSvc = warehouseSvc;
        }

        public void Run() {
            while (true) {
                System.Console.OutputEncoding = Encoding.UTF8;
                System.Console.InputEncoding = Encoding.UTF8;
                System.Console.Clear();
                System.Console.WriteLine("=== PRACOWNICY ===");
                var employees = _employeeSvc.GetAll().ToList();

                if (!employees.Any()) {
                    System.Console.WriteLine("Brak pracowników.");
                } else {
                    for (int i = 0; i < employees.Count; i++) {
                        var e = employees[i];
                        var warehouseName = e.Warehouse?.Name ?? "(brak)";
                        System.Console.WriteLine($"{i + 1}) {e.FirstName} {e.LastName} | {e.Position} | Magazyn: {warehouseName}");
                    }
                }

                System.Console.WriteLine();
                System.Console.WriteLine("1) Wejdź w szczegóły wybranego pracownika");
                System.Console.WriteLine("2) Dodaj nowego pracownika");
                System.Console.WriteLine("3) Pokaż pracowników przypisanych do magazynu");
                System.Console.WriteLine("0) Powrót");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        if (!employees.Any()) {
                            System.Console.WriteLine("Brak pracowników.");
                            ConsoleHelpers.Pause();
                        } else {
                            int idx = ConsoleHelpers.ReadIndex($"Podaj numer pracownika (1..{employees.Count}): ", employees.Count);
                            if (idx < 0) {
                                System.Console.WriteLine("Nieprawidłowy numer.");
                                ConsoleHelpers.Pause();
                            } else {
                                var employeeId = employees[idx].Id;
                                EmployeeDetailsMenu(employeeId);
                            }
                        }
                        break;
                    case '2':
                        AddEmployee();
                        ConsoleHelpers.Pause();
                        break;
                    case '3':
                        ShowEmployeesByWarehouse();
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

        private void AddEmployee() {
            System.Console.Write("Podaj login: ");
            var login = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj hasło (hash): ");
            var passwordHash = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj email: ");
            var email = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj imię: ");
            var firstName = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj nazwisko: ");
            var lastName = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj datę zatrudnienia (yyyy-MM-dd): ");
            if (!DateTime.TryParse(System.Console.ReadLine(), out var hireDate)) {
                System.Console.WriteLine("Nieprawidłowy format daty.");
                return;
            }

            System.Console.Write("Podaj stanowisko: ");
            var position = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Podaj ID magazynu (opcjonalne, naciśnij Enter, aby pominąć): ");
            var warehouseIdInput = System.Console.ReadLine();
            Guid? warehouseId = null;
            if (!string.IsNullOrWhiteSpace(warehouseIdInput) && Guid.TryParse(warehouseIdInput, out var parsedId)) {
                warehouseId = parsedId;
            }

            try {
                var id = _employeeSvc.CreateEmployee(login, passwordHash, email, firstName, lastName, hireDate, position, warehouseId);
                System.Console.WriteLine($"Dodano pracownika. ID: {id}");
            } catch (Exception ex) {
                System.Console.WriteLine($"Błąd: {ex.Message}");
            }
        }

        private void ShowEmployeesByWarehouse() {
            var warehouses = _warehouseSvc.GetAll().ToList();
            if (!warehouses.Any()) {
                System.Console.WriteLine("Brak magazynów.");
                return;
            }

            System.Console.WriteLine("\n--- Magazyny ---");
            for (int i = 0; i < warehouses.Count; i++) {
                System.Console.WriteLine($"{i + 1}) {warehouses[i].Name}");
            }

            int idx = ConsoleHelpers.ReadIndex($"Wybierz numer magazynu (1..{warehouses.Count}): ", warehouses.Count);
            if (idx < 0) {
                System.Console.WriteLine("Nieprawidłowy numer.");
                return;
            }

            var warehouseId = warehouses[idx].Id;
            var employees = _employeeSvc.GetByWarehouse(warehouseId);

            if (!employees.Any()) {
                System.Console.WriteLine($"Brak pracowników przypisanych do magazynu {warehouses[idx].Name}");
                return;
            }

            System.Console.WriteLine($"\n--- Pracownicy w magazynie {warehouses[idx].Name} ---");
            foreach (var e in employees) {
                System.Console.WriteLine($"{e.FirstName} {e.LastName} | {e.Position} | Zatrudniony: {e.HireDate:yyyy-MM-dd}");
            }
        }

        private void EmployeeDetailsMenu(Guid employeeId) {
            while (true) {
                var employee = _employeeSvc.Get(employeeId);
                if (employee is null) {
                    System.Console.WriteLine("Pracownik nie istnieje.");
                    ConsoleHelpers.Pause();
                    return;
                }

                System.Console.Clear();
                System.Console.WriteLine($"=== PRACOWNIK: {employee.FirstName} {employee.LastName} ===");
                System.Console.WriteLine($"Login: {employee.Login}");
                System.Console.WriteLine($"Email: {employee.Email}");
                System.Console.WriteLine($"Stanowisko: {employee.Position}");
                System.Console.WriteLine($"Data zatrudnienia: {employee.HireDate:yyyy-MM-dd}");
                System.Console.WriteLine($"Magazyn: {employee.Warehouse?.Name ?? "(brak przypisania)"}");
                System.Console.WriteLine();
                System.Console.WriteLine("1) Zmień stanowisko");
                System.Console.WriteLine("2) Przypisz do magazynu");
                System.Console.WriteLine("3) Usuń z magazynu");
                System.Console.WriteLine("4) Usuń (deaktywuj)");
                System.Console.WriteLine("0) Powrót");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        System.Console.Write("Podaj nowe stanowisko: ");
                        var newPosition = System.Console.ReadLine() ?? string.Empty;
                        if (_employeeSvc.UpdatePosition(employeeId, newPosition))
                            System.Console.WriteLine("Stanowisko zostało zmienione.");
                        else
                            System.Console.WriteLine("Nie udało się zmienić stanowiska.");
                        ConsoleHelpers.Pause();
                        break;
                    case '2':
                        var warehouses = _warehouseSvc.GetAll().ToList();
                        if (!warehouses.Any()) {
                            System.Console.WriteLine("Brak magazynów.");
                            ConsoleHelpers.Pause();
                            break;
                        }
                        System.Console.WriteLine("\n--- Magazyny ---");
                        for (int i = 0; i < warehouses.Count; i++) {
                            System.Console.WriteLine($"{i + 1}) {warehouses[i].Name}");
                        }
                        int idx = ConsoleHelpers.ReadIndex($"Wybierz numer magazynu (1..{warehouses.Count}): ", warehouses.Count);
                        if (idx >= 0) {
                            if (_employeeSvc.AssignToWarehouse(employeeId, warehouses[idx].Id))
                                System.Console.WriteLine("Pracownik został przypisany do magazynu.");
                            else
                                System.Console.WriteLine("Nie udało się przypisać pracownika.");
                        }
                        ConsoleHelpers.Pause();
                        break;
                    case '3':
                        if (_employeeSvc.RemoveFromWarehouse(employeeId))
                            System.Console.WriteLine("Pracownik został usunięty z magazynu.");
                        else
                            System.Console.WriteLine("Nie udało się usunąć pracownika z magazynu.");
                        ConsoleHelpers.Pause();
                        break;
                    case '4':
                        if (_employeeSvc.Delete(employeeId))
                            System.Console.WriteLine("Pracownik został deaktywowany.");
                        else
                            System.Console.WriteLine("Nie udało się deaktywować pracownika.");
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