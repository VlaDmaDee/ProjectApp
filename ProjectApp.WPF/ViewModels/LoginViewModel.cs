using System.Windows;
using System.Windows.Input;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class LoginViewModel : ViewModelBase {
        private readonly IUserService _userService;
        private readonly IUserContext _userContext;

        // Akcja, która poinformuje App.xaml.cs, że logowanie się udało
        public event Action? OnLoginSuccess;
        public event Action? OnCloseRequest;

        private string _login = "";
        public string Login { get => _login; set => SetProperty(ref _login, value); }

        private string _password = "";
        public string Password { get => _password; set => SetProperty(ref _password, value); }

        public ICommand LoginCommand { get; }
        public ICommand CloseCommand { get; }

        public LoginViewModel(IUserService userService, IUserContext userContext) {
            _userService = userService;
            _userContext = userContext;

            LoginCommand = new RelayCommand(_ => Authenticate());
            CloseCommand = new RelayCommand(_ => OnCloseRequest?.Invoke());
        }

        private void Authenticate() {
            try {
                var user = _userService.Authenticate(Login, Password);
                if (user != null) {
                    // Ustawiamy użytkownika w globalnym kontekście
                    _userContext.CurrentUser = user;

                    // Informujemy widok/aplikację o sukcesie
                    OnLoginSuccess?.Invoke();
                } else {
                    MessageBox.Show("Błędny login lub hasło.", "Błąd logowania", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            } catch (Exception ex) {
                MessageBox.Show($"Błąd: {ex.Message}");
            }
        }
    }
}