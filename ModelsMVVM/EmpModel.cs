public class Employee
{
    public int Id { get; set; } // Скрытое поле, для UPDATE/DELETE
    public DateTime? CertDate { get; set; }
    public string Fio { get; set; }
    public int? AreaId { get; set; }
    public int? CategoryId { get; set; }
    public int? SpecId { get; set; }
    public int? SysUserId { get; set; }

    // Дополнительные поля для красивого отображения в ComboBox
    public string SpecName { get; set; }
    public string CategoryName { get; set; }
    public string SysUserLogin { get; set; }
}
public class ComboItem
{
        public int Id { get; set; }
        public string Name { get; set; }
        public string Display => Name;
}
public class PatientItem
{
    public string Snils { get; set; } = null!;
    public string CardNum { get; set; } = null!;
    public long Polis { get; set; }
    public string Fio { get; set; } = null!;
    public string Pol { get; set; } = null!;          // string
    public DateTime Birthdate { get; set; }           // DateTime
    public string Workplace { get; set; } = null!;
    public int Streetid { get; set; }
    public string StreetName { get; set; }
    public string HouseNum { get; set; } = null!;
    public string FlatNum { get; set; } = null!;
    public int? AreaId { get; set; }

    public string Display => $"{Fio} ({Snils})";
}