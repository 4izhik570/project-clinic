using MIS_Clinic.ViewModelsMVVM;
using System.Windows;
using System.Windows.Controls;

namespace MIS_Clinic
{
    public partial class DictionariesWindow : Window
    {
        private DictionariesViewModel _vm;
        public DictionariesWindow()
        {
            InitializeComponent();
            _vm = new DictionariesViewModel();
            DataContext = _vm;
        }

        private void BtnDeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not DictionariesViewModel vm) return;

            // Найти DataGrid на активной вкладке
            var tab = Tabs.SelectedItem as TabItem;
            var grid = tab?.Content as DataGrid;
            if (grid == null) return;

            var selected = grid.SelectedItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите строку для удаления.");
                return;
            }

            // Подтверждение
            if (MessageBox.Show("Удалить выбранную строку?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            vm.DeleteSelectedCommand.Execute(selected);
        }
    }
}