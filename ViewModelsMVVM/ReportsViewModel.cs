using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;
using System.Collections.ObjectModel;

namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class ReportsViewModel : ObservableObject
    {
        private readonly IReportService _reportService;

        public List<int> Months { get; } = Enumerable.Range(1, 12).ToList();
        public List<int> Years { get; } = new() { DateTime.Today.Year - 1, DateTime.Today.Year, DateTime.Today.Year + 1 };
        public ObservableCollection<ReportRow> Rows { get; } = new();
        public ObservableCollection<ChartBar> Bars { get; } = new();

        [ObservableProperty]
        private int _selectedYear;

        [ObservableProperty]
        private int _selectedMonth;

        public ReportsViewModel() : this(new ReportService()) { }

        public ReportsViewModel(IReportService reportService)
        {
            _reportService = reportService;
            SelectedYear = DateTime.Today.Year;
            SelectedMonth = DateTime.Today.Month;
        }

        [RelayCommand]
        private void BuildReport()
        {
            const double ChartHeight = 220;
            Rows.Clear();
            Bars.Clear();

            var data = _reportService.GetMorbidityByMonth(SelectedYear, SelectedMonth);
            if (data.Count == 0) return;

            int max = data.Max(x => x.Count);

            foreach (var d in data)
            {
                Rows.Add(d);
                Bars.Add(new ChartBar
                {
                    DiagId = d.DiagId,
                    DiagName = d.DiagName,
                    Count = d.Count,
                    Height = max == 0 ? 0 : (double)d.Count / max * ChartHeight
                });
            }
        }
    }

    public class ChartBar
    {
        public string DiagId { get; set; }
        public string DiagName { get; set; }
        public int Count { get; set; }
        public double Height { get; set; } // пиксели для Rectangle
    }
}