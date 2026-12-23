using MIS_Clinic.ModelsMVVM;
using MIS_Clinic.ViewModelsMVVM;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;

namespace MIS_Clinic
{
    public partial class AppointmentWindow : Window
    {
        private readonly AppointmentViewModel _vm;

        public AppointmentWindow()
        {
            InitializeComponent();

            _vm = new AppointmentViewModel();
            DataContext = _vm;

            _vm.DataChanged += OnDataChanged;
            _vm.BookRequested += OnBookRequested;
            _vm.CancelRequested += OnCancelRequested;
        }

        private void OnDataChanged()
        {
            BuildColumns();
            GridSlots.ItemsSource = _vm.Rows;
        }

        private void BuildColumns()
        {
            GridSlots.Columns.Clear();

            GridSlots.Columns.Add(new DataGridTextColumn
            {
                Header = "Время",
                Binding = new Binding(nameof(SlotRow.TimeLabel)),
                Width = new DataGridLength(110)
            });

            foreach (var dateKey in _vm.Dates)
            {
                GridSlots.Columns.Add(new DataGridTemplateColumn
                {
                    Header = dateKey,
                    CellTemplate = BuildSlotCellTemplate(dateKey),
                    Width = new DataGridLength(1, DataGridLengthUnitType.Star)
                });
            }
        }

        private DataTemplate BuildSlotCellTemplate(string dateKey)
        {
            string xaml = $@"
<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
              xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
    <TextBlock Text='{{Binding [{dateKey}]}}'
               Padding='4,2'
               HorizontalAlignment='Stretch'
               VerticalAlignment='Stretch'
               TextAlignment='Center'>
        <TextBlock.Style>
            <Style TargetType='TextBlock'>
                <Setter Property='Background' Value='Transparent'/>
                <Style.Triggers>
                    <DataTrigger Binding='{{Binding [{dateKey}].IsBusy}}' Value='True'>
                        <Setter Property='Background' Value='LightBlue'/>
                        <Setter Property='FontWeight' Value='Bold'/>
                    </DataTrigger>
                    <DataTrigger Binding='{{Binding [{dateKey}]}}' Value='{{x:Null}}'>
                        <Setter Property='Background' Value='LightGray'/>
                    </DataTrigger>
                </Style.Triggers>
            </Style>
        </TextBlock.Style>
    </TextBlock>
</DataTemplate>";
            return (DataTemplate)XamlReader.Parse(xaml);
        }

        private void GridSlots_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (GridSlots.CurrentCell.Column == null) return;

            int colIndex = GridSlots.Columns.IndexOf(GridSlots.CurrentCell.Column);
            if (colIndex <= 0) return;

            if (GridSlots.CurrentItem is not SlotRow row) return;

            string dateKey = _vm.Dates[colIndex - 1];
            var cell = row[dateKey];

            _vm.HandleDoubleClick(dateKey, row.TimeLabel, cell);
        }

        private void OnBookRequested(string dateKey, string timeLabel, int empId)
        {
            var dlg = new AppointmentInputWindow(dateKey, timeLabel, empId)
            {
                Owner = this
            };
            if (dlg.ShowDialog() != true) return;

            string snils = dlg.Snils;
            if (string.IsNullOrWhiteSpace(snils)) return;

            // Найти visitScheduleId по (dateKey, timeLabel) в текущей матрице
            int? visitScheduleId = FindVisitScheduleId(dateKey, timeLabel);
            if (visitScheduleId == null) return;

            _vm.BookPatient(visitScheduleId.Value, snils);
        }

        private int? FindVisitScheduleId(string dateKey, string timeLabel)
        {
            foreach (var row in _vm.Rows)
            {
                if (row.TimeLabel != timeLabel) continue;
                var cell = row[dateKey];
                if (cell != null) return cell.VisitScheduleId;
            }
            return null;
        }

        private void OnCancelRequested(int visitScheduleId, string dateKey, string timeLabel)
        {
            if (MessageBox.Show(
                $"Слот {dateKey} {timeLabel} занят. Отменить запись?",
                "Отмена записи",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            _vm.CancelSlot(visitScheduleId);
        }
    }
}