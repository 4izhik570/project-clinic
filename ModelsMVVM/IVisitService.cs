using System.Windows.Documents;

namespace MIS_Clinic.ModelsMVVM
{
    public interface IVisitService
    {
        List<VisitItem> GetVisitsForDate(int empId, DateTime date);
        bool SaveDiagnosis(int visitScheduleId, string maindiagId);
        List<MainDiagItem> GetDiagnoses();   // справочник maindiag для ComboBox
    }
}
public class VisitItem
{
    public int VisitScheduleId { get; set; }
    public DateTime VFrom { get; set; }
    public DateTime VTo { get; set; }
    public string PatientSnils { get; set; }
    public string PatientFio { get; set; }
    public string MainDiagId { get; set; }
    public string MainDiagName { get; set; }
}
public class MainDiagItem
{
    public string Id { get; set; }
    public string Name { get; set; }
}