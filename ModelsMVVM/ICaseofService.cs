namespace MIS_Clinic.ModelsMVVM
{
    public interface ICaseofService
    {
        List<CaseofItem> GetCaseofByVisit(int visitScheduleId);
        List<TypeCaseItem> GetTypeCases();
        int AddCaseof(int visitScheduleId, int typeCaseId, int quantity);
        bool UpdateCaseof(int caseofId, int typeCaseId, int quantity);
        bool DeleteCaseof(int caseofId);
    }
}
public class CaseofItem
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public int TypeCaseId { get; set; }
    public string TypeCaseName { get; set; }
    public int VisitScheduleId { get; set; }
}

public class TypeCaseItem
{
    public int Id { get; set; }
    public string Name { get; set; }
}