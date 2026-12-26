
namespace MIS_Clinic.ModelsMVVM
{
    public interface IPatientService
    {
        List<PatientItem> GetAllPatients();
        List<ComboItem> GetStreets();

        void AddPatient(PatientItem p);
        void UpdatePatient(PatientItem p);
        void DeletePatient(string snils);
        bool IsTherapist(int empId);
        int? GetDoctorArea(int empId);
        int? GetPatientArea(string snils);
        bool Exists(string snils);
        bool SnilsIsValid(string snils, out string errorMessage);
    }
}