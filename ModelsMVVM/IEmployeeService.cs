namespace MIS_Clinic.ModelsMVVM
{
    public interface IEmployeeService
    {
        List<Employee> GetEmployees();
        List<ComboItem> GetSpecs();
        List<ComboItem> GetCategories();
        List<ComboItem> GetSysUsers();

        void SaveEmployee(Employee emp);   // INSERT или UPDATE (Id == 0 — INSERT)
        void DeleteEmployee(int id);
    }
}