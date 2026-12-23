namespace MIS_Clinic.ModelsMVVM
{
    public interface IPatientService
    {
        List<PatientItem> GetAllPatients();
        List<PatientItem> GetPatientsForDoctor(int empId);
        bool IsTherapist(int empId);
        int? GetPatientArea(string snils);
        int? GetDoctorArea(int empId);
    }
}