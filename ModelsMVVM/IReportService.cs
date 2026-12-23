namespace MIS_Clinic.ModelsMVVM
{
    public interface IReportService
    {
        List<ReportRow> GetMorbidityByMonth(int year, int month);
    }
}
public class ReportRow
{
    public string DiagId { get; set; }
    public string DiagName { get; set; }
    public int Count { get; set; }
}