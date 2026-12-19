using CommunityToolkit.Mvvm.ComponentModel;

namespace MIS_Clinic.ModelsMVVM
{
    public interface IDictionaryService
    {
        List<SpecRow> GetSpecs();
        List<NameRow> GetSimple(string table); // category, typecase, dayweek, status
        List<StreetRow> GetStreets();
        List<MainDiagRow> GetMainDiags();

        void SaveSpecs(List<SpecRow> inserted, List<SpecRow> updated, List<SpecRow> deleted);
        void SaveSimple(string table, List<NameRow> inserted, List<NameRow> updated, List<NameRow> deleted);
        void SaveStreets(List<StreetRow> inserted, List<StreetRow> updated, List<StreetRow> deleted);
        void SaveMainDiags(List<MainDiagRow> inserted, List<MainDiagRow> updated, List<MainDiagRow> deleted);
    }
}
public partial class SpecRow : ObservableObject
{
    public int Id { get; set; }

    [ObservableProperty]
    private string _name;

    [ObservableProperty]
    private int? _vMinutes;
}

public class NameRow
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class StreetRow
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int? AreaId { get; set; }
}

public class MainDiagRow
{
    public string Id { get; set; }   // char(5) — редактируемое поле
    public string Name { get; set; }
}