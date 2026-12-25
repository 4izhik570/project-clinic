using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;
using System.Collections.ObjectModel;
using OxyPlot.SkiaSharp;
using System.IO;

namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class ReportsViewModel : ObservableObject
    {
        private readonly IReportService _reportService;

        public List<MonthItem> Months { get; }
        public List<int> Years { get; } = new() { DateTime.Today.Year - 1, DateTime.Today.Year, DateTime.Today.Year + 1 };
        public ObservableCollection<ReportRow> Rows { get; } = new();

        [ObservableProperty]
        private int _selectedYear;

        [ObservableProperty]
        private MonthItem _selectedMonth;

        public ReportsViewModel() : this(new ReportService()) { }

        public ReportsViewModel(IReportService reportService)
        {
            _reportService = reportService;
            Months = new List<MonthItem>
            {
                new() { Num = 1,  Name = "Январь" },
                new() { Num = 2,  Name = "Февраль" },
                new() { Num = 3,  Name = "Март" },
                new() { Num = 4,  Name = "Апрель" },
                new() { Num = 5,  Name = "Май" },
                new() { Num = 6,  Name = "Июнь" },
                new() { Num = 7,  Name = "Июль" },
                new() { Num = 8,  Name = "Август" },
                new() { Num = 9,  Name = "Сентябрь" },
                new() { Num = 10, Name = "Октябрь" },
                new() { Num = 11, Name = "Ноябрь" },
                new() { Num = 12, Name = "Декабрь" }
            };
            SelectedYear = DateTime.Today.Year;
            SelectedMonth = Months[DateTime.Today.Month - 1];
        }

        // Модель графика OxyPlot
        [ObservableProperty]
        private PlotModel _plotModel;

        [RelayCommand]
        private void BuildReport()
        {
            Rows.Clear();

            if (SelectedMonth == null)
            {
                System.Windows.MessageBox.Show("Выберите месяц.");
                return;
            }

            var data = _reportService.GetMorbidityByMonth(SelectedYear, SelectedMonth.Num);
            if (data.Count == 0)
            {
                System.Windows.MessageBox.Show("За выбранный месяц нет данных по диагнозам.");
                PlotModel = new PlotModel { Title = "Анализ заболеваемости" };
                return;
            }

            foreach (var d in data)
                Rows.Add(d);

            PlotModel = BuildPlotModel(data, SelectedMonth, SelectedYear);
        }

        private static PlotModel BuildPlotModel(
            List<ReportRow> data, MonthItem month, int year)
        {
            var model = new PlotModel {};

            var legend = new Legend
            {
                LegendPlacement = LegendPlacement.Outside,
                LegendPosition = LegendPosition.BottomCenter,
                LegendOrientation = LegendOrientation.Horizontal
            };
            model.Legends.Add(legend);

            // Категориальная ось X (диагнозы)
            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                Key = "CategoryAxis",
                Title = "Диагноз",
                Angle = -45, // наклон подписей, чтобы не налезали
            };

            foreach (var d in data)
            {
                // В подписи — название
                string name = d.DiagName ?? "";
                categoryAxis.Labels.Add(name);
            }

            // Числовая ось Y (количество)
            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Key = "ValueAxis",
                Title = "Количество",
                MinimumPadding = 0,
                AbsoluteMinimum = 0,
                Minimum = 0
            };

            model.Axes.Add(categoryAxis);
            model.Axes.Add(valueAxis);

            // Столбчатая серия
            var barSeries = new BarSeries
            {
                Title = "Количество случаев",
                FillColor = OxyColors.SteelBlue,
                StrokeColor = OxyColors.SteelBlue,
                StrokeThickness = 1,
                LabelPlacement = LabelPlacement.Inside,
                LabelFormatString = "{0}",
                XAxisKey = "ValueAxis",      // значения — по горизонтальной оси X
                YAxisKey = "CategoryAxis"    // категории — по вертикальной оси Y
            };

            foreach (var d in data)
                barSeries.Items.Add(new BarItem { Value = d.Count });

            model.Series.Add(barSeries);

            return model;
        }

        [RelayCommand]
        private void ExportPdf()
        {
            if (Rows.Count == 0)
            {
                System.Windows.MessageBox.Show("Сначала постройте отчёт.");
                return;
            }

            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PDF-файл (*.pdf)|*.pdf",
                FileName = $"Анализ_заболеваемости_{SelectedMonth.Name}_{SelectedYear}.pdf"
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                // 1. Рендерим PlotModel в PNG
                byte[] png = null;
                if (PlotModel != null)
                {
                    using var ms = new MemoryStream();
                    var exporter = new PngExporter
                    {
                        Width = 1000,
                        Height = 600
                    };
                    exporter.Export(PlotModel, ms);
                    png = ms.ToArray();
                }

                // 2. Генерируем PDF через сервис
                var title = "Анализ заболеваемости";
                var subtitle = $"за {SelectedMonth.Name} {SelectedYear}";
                _reportService.ExportToPdf(dlg.FileName, Rows.ToList(), png, title, subtitle);

                System.Windows.MessageBox.Show($"Отчёт сохранён: {dlg.FileName}");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка экспорта: {ex.Message}");
            }
        }
    }
}