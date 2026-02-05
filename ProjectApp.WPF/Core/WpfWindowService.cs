using System.Windows;
using ProjectApp.WPF.ViewModels;
using ProjectApp.WPF.Views;

namespace ProjectApp.WPF.Core {
    public class WpfWindowService : IWindowService {
        public void ShowError(string message) {
            MessageBox.Show(message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public void ShowMessage(string message, string title) {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public bool ShowDialog(ViewModelBase viewModel) {
            Window? win = null;

            // Fabryka okien w zależności od typu ViewModelu
            if (viewModel is WarehouseEditorViewModel whVm) {
                win = new WarehouseEditorWindow { DataContext = whVm };
                whVm.RequestClose += (r) => { win.DialogResult = r; win.Close(); };
            } else if (viewModel is ProductEditorViewModel prodVm) {
                win = new ProductEditorWindow { DataContext = prodVm };
                prodVm.RequestClose += (r) => { win.DialogResult = r; win.Close(); };
            } else if (viewModel is CustomerEditorViewModel custVm) {
                win = new CustomerEditorWindow { DataContext = custVm };
                custVm.RequestClose += (r) => { win.DialogResult = r; win.Close(); };
            } else if (viewModel is EmployeeEditorViewModel empVm) {
                win = new EmployeeEditorWindow { DataContext = empVm };
                empVm.RequestClose += (r) => { win.DialogResult = r; win.Close(); };
            } else if (viewModel is StockLevelEditorViewModel stockVm) {
                win = new StockLevelEditorWindow { DataContext = stockVm };
                stockVm.RequestClose += (r) => { win.DialogResult = r; win.Close(); };
            } else if (viewModel is OrderEditorViewModel ordVm) {
                win = new OrderEditorWindow { DataContext = ordVm }; // Utwórz plik XAML z ComboBoxem Klienta i TextBoxem Adresu
                ordVm.RequestClose += (r) => { win.DialogResult = r; win.Close(); };
            } else if (viewModel is OrderItemsViewModel ordItemsVm) {
                win = new OrderItemsWindow { DataContext = ordItemsVm }; // Utwórz plik XAML z Gridem Pozycji i Formularzem dodawania (Prod + Ilość)
                                                                         // To okno może nie mieć RequestClose w standardowy sposób, tylko guzik Zamknij
            } else if (viewModel is PickingListEditorViewModel pickVm) {
                win = new PickingListEditorWindow { DataContext = pickVm }; // Utwórz XAML z dwoma ComboBoxami
                pickVm.RequestClose += (r) => { win.DialogResult = r; win.Close(); };
            } else if (viewModel is UserEditorViewModel usrVm) {
                win = new UserEditorWindow { DataContext = usrVm }; // Utwórz XAML
                usrVm.RequestClose += (r) => { win.DialogResult = r; win.Close(); };
            }

            // Jeśli znaleziono pasujące okno, wyświetl je
            if (win != null) {
                return win.ShowDialog() ?? false;
            }

            return false;
        }
    }
}