using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class EmployeeListViewModel : ViewModelBase {
        private readonly IEmployeeService _employeeService;
        // Potrzebny tylko po to, aby przekazać go do Editora (do wypełnienia ComboBoxa)
        private readonly IWarehouseService _warehouseService;
        private readonly IWindowService _windowService;
        private Employee? _selectedEmployee;

        // Kolekcja powiązana z DataGridem w widoku
        public ObservableCollection<Employee> Employees { get; } = new();

        // Wybrany wiersz w tabeli
        public Employee? SelectedEmployee {
            get => _selectedEmployee;
            set {
                SetProperty(ref _selectedEmployee, value);
                // Odświeżenie stanu przycisków (aktywne tylko gdy coś wybrano)
                (EditCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public EmployeeListViewModel(IEmployeeService employeeService, IWarehouseService warehouseService, IWindowService windowService) {
            _employeeService = employeeService;
            _warehouseService = warehouseService;
            _windowService = windowService;

            // Konfiguracja komend
            AddCommand = new RelayCommand(_ => Add());
            EditCommand = new RelayCommand(_ => Edit(), _ => SelectedEmployee != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedEmployee != null);
            RefreshCommand = new RelayCommand(_ => LoadData());

            // Załadowanie danych przy starcie
            LoadData();
        }

        private void LoadData() {
            Employees.Clear();
            // Pobieramy wszystkich aktywnych pracowników
            var data = _employeeService.GetAll();
            foreach (var item in data) {
                Employees.Add(item);
            }
        }

        private void Add() {
            // Tworzymy ViewModel edytora, przekazując mu też serwis magazynów
            var editorVm = new EmployeeEditorViewModel(_employeeService, _warehouseService, _windowService);

            // Otwieramy okno dialogowe
            if (_windowService.ShowDialog(editorVm)) {
                LoadData(); // Odświeżamy listę po sukcesie
            }
        }

        private void Edit() {
            if (SelectedEmployee == null) return;

            // Tworzymy ViewModel edytora w trybie edycji (przekazujemy SelectedEmployee)
            var editorVm = new EmployeeEditorViewModel(_employeeService, _warehouseService, _windowService, SelectedEmployee);

            if (_windowService.ShowDialog(editorVm)) {
                LoadData();
            }
        }

        private void Delete() {
            if (SelectedEmployee == null) return;

            try {
                // Usuwanie (deaktywacja) pracownika
                _employeeService.Delete(SelectedEmployee.Id);
                LoadData();
            } catch (System.Exception ex) {
                _windowService.ShowError($"Nie udało się usunąć pracownika: {ex.Message}");
            }
        }
    }
}