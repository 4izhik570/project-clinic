using MIS_Clinic.ModelsMVVM;
using MIS_Clinic.Models;

namespace MIS_Clinic.ModelsMVVM
{
    public interface IAppointmentService
    {
        List<SlotItem> GetSlotsForWeek(int empId, DateTime weekStart, DateTime weekEnd);
        bool IsSlotFree(int visitScheduleId);
        void BookSlot(int visitScheduleId, string snils);
        void CancelAppointment(int visitScheduleId);
        string GetPatientFio(string snils);
        List<ComboItem> GetEmployees();
    }

    // Внутренний DTO для загрузки слотов (не путать с SlotCell — это «сырые» данные из БД)
    public class SlotItem
    {
        public int VisitScheduleId { get; set; }
        public DateTime VFrom { get; set; }
        public DateTime VTo { get; set; }
        public string PatientSnils { get; set; }
        public string PatientFio { get; set; }
    }
}