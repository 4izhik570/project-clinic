namespace MIS_Clinic
{
    public class ComboItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Display => Name;
    }
    public class SlotCell
    {
        public int VisitScheduleId { get; set; }   // ID строки в visitschedule
        public string PatientSnils { get; set; }
        public string PatientFio { get; set; }     // null, если свободно
        public bool IsBusy => !string.IsNullOrEmpty(PatientFio);
        public override string ToString() =>
            IsBusy ? PatientFio : "свободно";
    }

    public class SlotRow
    {
        public string TimeLabel { get; set; }
        public Dictionary<string, SlotCell> Cells { get; set; } = new();
        public SlotCell this[string dateKey] =>
            Cells.TryGetValue(dateKey, out var c) ? c : null;
    }
}