using ProjectApp.Console.Helpers;
using ProjectApp.ServiceAbstractions;
using ProjectApp.Services;
using System.Text;

namespace ProjectApp.Console.UI {
    public class AuditLogMenu {
        private readonly IAuditLogService _auditLogService;

        public AuditLogMenu(IAuditLogService auditLogService) {
            _auditLogService = auditLogService;
        }

        public void Run() {
            while (true) {
                System.Console.OutputEncoding = Encoding.UTF8;
                System.Console.InputEncoding = Encoding.UTF8;
                System.Console.Clear();
                System.Console.WriteLine("=== LOGI AUDYTOWE ===");
                System.Console.WriteLine("1) Pokaż wszystkie logi");
                System.Console.WriteLine("2) Wyszukaj logi po dacie");
                System.Console.WriteLine("3) Wyszukaj logi po akcji");
                System.Console.WriteLine("4) Wyszukaj logi po typie encji");
                System.Console.WriteLine("5) Zaawansowane wyszukiwanie");
                System.Console.WriteLine("0) Powrót");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        ShowAllLogs();
                        ConsoleHelpers.Pause();
                        break;
                    case '2':
                        SearchByDate();
                        ConsoleHelpers.Pause();
                        break;
                    case '3':
                        SearchByAction();
                        ConsoleHelpers.Pause();
                        break;
                    case '4':
                        SearchByEntityType();
                        ConsoleHelpers.Pause();
                        break;
                    case '5':
                        AdvancedSearch();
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

        private void ShowAllLogs() {
            var logs = _auditLogService.GetAll();
            if (!logs.Any()) {
                System.Console.WriteLine("Brak logów audytowych.");
                return;
            }

            System.Console.WriteLine("\n--- Wszystkie logi audytowe ---");
            DisplayLogs(logs);
        }

        private void SearchByDate() {
            try {
                System.Console.Write("Podaj datę początkową (yyyy-MM-dd): ");
                if (!DateTime.TryParse(System.Console.ReadLine(), out var fromDate)) {
                    System.Console.WriteLine("Nieprawidłowy format daty.");
                    return;
                }

                System.Console.Write("Podaj datę końcową (yyyy-MM-dd): ");
                if (!DateTime.TryParse(System.Console.ReadLine(), out var toDate)) {
                    System.Console.WriteLine("Nieprawidłowy format daty.");
                    return;
                }

                // Ustaw godzinę na koniec dnia dla daty końcowej
                toDate = toDate.AddDays(1).AddSeconds(-1);

                var logs = _auditLogService.GetByDateRange(fromDate, toDate);
                if (!logs.Any()) {
                    System.Console.WriteLine($"Brak logów w okresie {fromDate:yyyy-MM-dd} - {toDate:yyyy-MM-dd}");
                    return;
                }

                System.Console.WriteLine($"\n--- Logi z okresu {fromDate:yyyy-MM-dd} - {toDate:yyyy-MM-dd} ---");
                DisplayLogs(logs);
            } catch (Exception ex) {
                System.Console.WriteLine($"Błąd: {ex.Message}");
            }
        }

        private void SearchByAction() {
            System.Console.Write("Podaj fragment nazwy akcji do wyszukania: ");
            var action = System.Console.ReadLine();

            var logs = _auditLogService.Search(action: action);
            if (!logs.Any()) {
                System.Console.WriteLine($"Brak logów z akcją zawierającą: {action}");
                return;
            }

            System.Console.WriteLine($"\n--- Logi z akcją zawierającą: '{action}' ---");
            DisplayLogs(logs);
        }

        private void SearchByEntityType() {
            System.Console.Write("Podaj fragment nazwy typu encji do wyszukania: ");
            var entityType = System.Console.ReadLine();

            var logs = _auditLogService.Search(entityType: entityType);
            if (!logs.Any()) {
                System.Console.WriteLine($"Brak logów z typem encji zawierającym: {entityType}");
                return;
            }

            System.Console.WriteLine($"\n--- Logi z typem encji zawierającym: '{entityType}' ---");
            DisplayLogs(logs);
        }

        private void AdvancedSearch() {
            try {
                System.Console.Write("Podaj fragment nazwy akcji (opcjonalnie, Enter aby pominąć): ");
                var action = System.Console.ReadLine();
                if (string.IsNullOrWhiteSpace(action)) action = null;

                System.Console.Write("Podaj fragment nazwy typu encji (opcjonalnie, Enter aby pominąć): ");
                var entityType = System.Console.ReadLine();
                if (string.IsNullOrWhiteSpace(entityType)) entityType = null;

                DateTime? fromDate = null;
                DateTime? toDate = null;

                System.Console.Write("Podaj datę początkową (yyyy-MM-dd, opcjonalnie): ");
                var fromDateStr = System.Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(fromDateStr) && DateTime.TryParse(fromDateStr, out var parsedFromDate)) {
                    fromDate = parsedFromDate;
                }

                System.Console.Write("Podaj datę końcową (yyyy-MM-dd, opcjonalnie): ");
                var toDateStr = System.Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(toDateStr) && DateTime.TryParse(toDateStr, out var parsedToDate)) {
                    toDate = parsedToDate;
                    toDate = toDate.Value.AddDays(1).AddSeconds(-1); // Koniec dnia
                }

                var logs = _auditLogService.Search(action, entityType, fromDate, toDate);
                if (!logs.Any()) {
                    System.Console.WriteLine("Brak logów spełniających kryteria.");
                    return;
                }

                System.Console.WriteLine("\n--- Wyniki zaawansowanego wyszukiwania ---");
                DisplayLogs(logs);
            } catch (Exception ex) {
                System.Console.WriteLine($"Błąd: {ex.Message}");
            }
        }

        private void DisplayLogs(IReadOnlyList<ProjectApp.DataModel.AuditLog> logs) {
            foreach (var log in logs) {
                System.Console.WriteLine($"[{log.Timestamp:yyyy-MM-dd HH:mm:ss}] " +
                                       $"Akcja: {log.Action} | " +
                                       $"Encja: {log.EntityType} | " +
                                       $"Użytkownik: {log.User?.Login ?? "System"}");

                if (!string.IsNullOrEmpty(log.Details)) {
                    System.Console.WriteLine($"   Szczegóły: {log.Details}");
                }

                if (!string.IsNullOrEmpty(log.IpAddress)) {
                    System.Console.WriteLine($"   IP: {log.IpAddress}");
                }

                System.Console.WriteLine(); // Pusta linia między logami
            }

            System.Console.WriteLine($"\nZnaleziono {logs.Count} logów.");
        }
    }
}