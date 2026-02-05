namespace ProjectApp.WPF.Core {
    public interface IWindowService {
        void ShowMessage(string message, string title);
        void ShowError(string message);
        // Generyczna metoda do otwierania edytorów
        bool ShowDialog(ViewModelBase viewModel);
    }
}