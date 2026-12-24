namespace MIS_Clinic.ModelsMVVM
{
    public interface INurseService
    {
        List<NursePatientItem> GetPatientsWithProcedures();
        List<NurseProcedureItem> GetProceduresForVisit(int visitScheduleId);
        void MarkProcedureDone(int caseofId, int? empId);
    }
}
// Пациент с назначениями (для списка медсестры)
public class NursePatientItem
{
    public string PatientSnils { get; set; }
    public string PatientFio { get; set; }
    public int VisitScheduleId { get; set; }
    public string Display => $"{PatientFio} ({PatientSnils})";
}

// Назначение (caseof) с названием процедуры
public class NurseProcedureItem
{
    public int CaseofId { get; set; }
    public int VisitScheduleId { get; set; }
    public int TypeCaseId { get; set; }
    public string TypeCaseName { get; set; }
    public int Quantity { get; set; }
    public string Display => $"{TypeCaseName} — осталось {Quantity}";
}