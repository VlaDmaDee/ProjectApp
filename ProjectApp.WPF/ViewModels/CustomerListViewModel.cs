using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class CustomerListViewModel : ViewModelBase {
        private readonly ICustomerService _customerService;
        private readonly IWindowService _windowService;
        private Customer? _selectedCustomer;

        // Kolekcja powiązana z DataGridem w widoku
        public ObservableCollection<Customer> Customers { get; } = new();

        // Wybrany wiersz w tabeli
        public Customer? SelectedCustomer {
            get => _selectedCustomer;
            set {
                SetProperty(ref _selectedCustomer, value);
                // Odświeżamy stan przycisków Edytuj/Usuń (działają tylko gdy coś wybrano)
                (EditCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public CustomerListViewModel(ICustomerService customerService, IWindowService windowService) {
            _customerService = customerService;
            _windowService = windowService;

            // Konfiguracja komend
            AddCommand = new RelayCommand(_ => Add());
            // Edycja i usuwanie możliwe tylko, gdy SelectedCustomer != null
            EditCommand = new RelayCommand(_ => Edit(), _ => SelectedCustomer != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedCustomer != null);
            RefreshCommand = new RelayCommand(_ => LoadData());

            // Załadowanie danych przy starcie
            LoadData();
        }

        private void LoadData() {
            Customers.Clear();
            var data = _customerService.GetAll();
            foreach (var item in data) {
                Customers.Add(item);
            }
        }

        private void Add() {
            // Tworzymy ViewModel edytora bez przekazywania obiektu (tryb dodawania)
            var editorVm = new CustomerEditorViewModel(_customerService, _windowService);

            // Otwieramy okno dialogowe
            if (_windowService.ShowDialog(editorVm)) {
                LoadData(); // Odświeżamy listę po sukcesie
            }
        }

        private void Edit() {
            if (SelectedCustomer == null) return;

            // Tworzymy ViewModel edytora z wybranym klientem (tryb edycji)
            var editorVm = new CustomerEditorViewModel(_customerService, _windowService, SelectedCustomer);

            if (_windowService.ShowDialog(editorVm)) {
                LoadData();
            }
        }

        private void Delete() {
            if (SelectedCustomer == null) return;

            try {
                // Usuwanie (deaktywacja) klienta przez serwis
                _customerService.Delete(SelectedCustomer.Id);
                LoadData();
            } catch (System.Exception ex) {
                _windowService.ShowError($"Nie udało się usunąć klienta: {ex.Message}");
            }
        }
    }
}