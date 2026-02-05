using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class CustomerEditorViewModel : ViewModelBase {
        private readonly ICustomerService _customerService;
        private readonly IWindowService _windowService;
        private readonly Guid? _editingId; // ID edytowanego klienta

        private string _companyName = "";
        private string _address = "";
        private string _nip = "";
        private string _email = "";
        private string _phone = "";

        public string Title => _editingId.HasValue ? "Edytuj Klienta" : "Dodaj Klienta";

        public string CompanyName { get => _companyName; set => SetProperty(ref _companyName, value); }
        public string Address { get => _address; set => SetProperty(ref _address, value); }
        public string NIP { get => _nip; set => SetProperty(ref _nip, value); }
        public string Email { get => _email; set => SetProperty(ref _email, value); }
        public string Phone { get => _phone; set => SetProperty(ref _phone, value); }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public event Action<bool>? RequestClose;

        public CustomerEditorViewModel(ICustomerService customerService, IWindowService windowService, Customer? customer = null) {
            _customerService = customerService;
            _windowService = windowService;

            if (customer != null) {
                // Tryb EDYCJI: Wczytujemy dane do formularza
                _editingId = customer.Id;
                CompanyName = customer.CompanyName;
                Address = customer.Address;
                NIP = customer.NIP;
                Email = customer.Email;
                Phone = customer.Phone;
            }

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        private void Save() {
            try {
                if (_editingId.HasValue) {
                    // --- POPRAWKA ---
                    // Używamy nowej metody Update, która aktualizuje WSZYSTKIE pola (NIP, Email, Telefon też!)
                    _customerService.Update(_editingId.Value, CompanyName, Address, NIP, Email, Phone);
                } else {
                    // Tryb DODAWANIA
                    _customerService.Create(CompanyName, Address, NIP, Email, Phone);
                }

                // Zamykamy okno z sukcesem
                RequestClose?.Invoke(true);
            } catch (Exception ex) {
                _windowService.ShowError($"Błąd zapisu: {ex.Message}");
            }
        }
    }
}