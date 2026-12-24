
namespace MIS_Clinic.ModelsMVVM
{
    public interface IPatientService
    {
        List<PatientItem> GetAllPatients();
        bool IsTherapist(int empId);
        int? GetDoctorArea(int empId);
        int? GetPatientArea(string snils);
    }
}