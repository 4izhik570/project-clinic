namespace MIS_Clinic.ModelsMVVM
{
    public interface IReportService
    {
        List<ReportRow> GetMorbidityByMonth(int year, int month);
        void ExportToPdf(string filePath, List<ReportRow> rows, byte[] plotPng, string title, string subtitle);
    }
}
public class ReportRow
{
    public string DiagId { get; set; }
    public string DiagName { get; set; }
    public int Count { get; set; }
}
public class MonthItem
{
    public int Num { get; set; }
    public string Name { get; set; }
}