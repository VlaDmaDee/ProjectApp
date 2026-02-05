using System.Windows.Input;

namespace ProjectApp.WPF.Core {
    public class RelayCommand : ICommand {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null) {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object? parameter) {
            _execute(parameter);
        }

        // To podpina się pod mechanizm odświeżania WPF
        public event EventHandler? CanExecuteChanged {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        // --- TO JEST METODA, KTÓREJ BRAKOWAŁO ---
        public void RaiseCanExecuteChanged() {
            // Wymusza na WPF ponowne sprawdzenie warunków CanExecute dla wszystkich komend
            CommandManager.InvalidateRequerySuggested();
        }
    }
}