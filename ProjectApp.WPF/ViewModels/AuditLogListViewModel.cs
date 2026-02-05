using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.Services;
using ProjectApp.WPF.Core;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading; // Do Dispatchera

namespace ProjectApp.WPF.ViewModels {
    public class AuditLogListViewModel : ViewModelBase {
        private readonly IAuditLogService _auditService;
        private readonly IWindowService _windowService;

        public ObservableCollection<AuditLog> AuditLogs { get; } = new();
        public ICommand RefreshCommand { get; }

        public AuditLogListViewModel(IAuditLogService auditService, IWindowService windowService) {
            _auditService = auditService;
            _windowService = windowService;

            RefreshCommand = new RelayCommand(_ => LoadData());

            // --- NOWE: SUBSKRYPCJA ZDARZENIA ---
            _auditService.LogAdded += OnLogAdded;

            LoadData();
        }

        // Metoda wywoływana automatycznie, gdy serwis zgłosi nowy log
        private void OnLogAdded() { 
            // Ponieważ zdarzenie może przyjść z innego wątku, bezpiecznie używamy Dispatchera
            // (choć w tej prostej aplikacji Memory wszystko idzie w UI Thread, to dobra praktyka)
            System.Windows.Application.Current.Dispatcher.Invoke(() => {
                LoadData();
            });
        }

        private void LoadData() {
            // Zapamiętujemy zaznaczenie, jeśli chcesz (opcjonalne)
            // ...

            AuditLogs.Clear();
            var logs = _auditService.GetAll();

            foreach (var item in logs) {
                AuditLogs.Add(item);
            }
        }
    }
}