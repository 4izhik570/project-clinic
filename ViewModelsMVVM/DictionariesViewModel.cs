using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;
using System.Collections.ObjectModel;

namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class DictionariesViewModel : ObservableObject
    {
        private readonly IDictionaryService _service;

        public ObservableCollection<SpecRow> Specs { get; } = new();
        public ObservableCollection<NameRow> Categories { get; } = new();
        public ObservableCollection<NameRow> TypeCases { get; } = new();
        public ObservableCollection<NameRow> DayWeeks { get; } = new();
        public ObservableCollection<NameRow> Statuses { get; } = new();
        public ObservableCollection<StreetRow> Streets { get; } = new();
        public ObservableCollection<MainDiagRow> MainDiags { get; } = new();

        // Снимки для вычисления изменений
        private List<SpecRow> _specSnap;
        private List<NameRow> _catSnap, _tcSnap, _dwSnap, _stSnap;
        private List<StreetRow> _streetSnap;
        private List<MainDiagRow> _mdSnap;

        public DictionariesViewModel() : this(new DictionaryService()) { }

        public DictionariesViewModel(IDictionaryService service)
        {
            _service = service;
            LoadAll();
        }

        [RelayCommand]
        private void LoadAll()
        {
            Specs.Clear(); Categories.Clear(); TypeCases.Clear();
            DayWeeks.Clear(); Statuses.Clear(); Streets.Clear(); MainDiags.Clear();

            var specs = _service.GetSpecs();
            specs.ForEach(Specs.Add);
            _specSnap = specs.Select(CloneSpec).ToList();

            var cats = _service.GetSimple("category");
            cats.ForEach(Categories.Add);
            _catSnap = cats.Select(CloneName).ToList();

            var tcs = _service.GetSimple("typecase");
            tcs.ForEach(TypeCases.Add);
            _tcSnap = tcs.Select(CloneName).ToList();

            var dws = _service.GetSimple("dayweek");
            dws.ForEach(DayWeeks.Add);
            _dwSnap = dws.Select(CloneName).ToList();

            var sts = _service.GetSimple("status");
            sts.ForEach(Statuses.Add);
            _stSnap = sts.Select(CloneName).ToList();

            var streets = _service.GetStreets();
            streets.ForEach(Streets.Add);
            _streetSnap = streets.Select(CloneStreet).ToList();

            var mds = _service.GetMainDiags();
            mds.ForEach(MainDiags.Add);
            _mdSnap = mds.Select(CloneMainDiag).ToList();
        }

        [RelayCommand]
        private void SaveAll()
        {
            try
            {
                // spec
                var (si, su, sd) = Diff(
                    _specSnap, Specs.ToList(),
                    key: x => x.Id,
                    same: (a, b) => a.Name == b.Name && a.VMinutes == b.VMinutes,
                    clone: CloneSpec);
                _service.SaveSpecs(si, su, sd);

                // category
                var (ci, cu, cd) = Diff(
                    _catSnap, Categories.ToList(),
                    key: x => x.Id, same: (a, b) => a.Name == b.Name, clone: CloneName);
                _service.SaveSimple("category", ci, cu, cd);
                // typecase
                var (ti, tu, td) = Diff(
                    _tcSnap, TypeCases.ToList(),
                    key: x => x.Id, same: (a, b) => a.Name == b.Name, clone: CloneName);
                _service.SaveSimple("typecase", ti, tu, td);

                // dayweek
                var (di, du, dd) = Diff(
                    _dwSnap, DayWeeks.ToList(),
                    key: x => x.Id, same: (a, b) => a.Name == b.Name, clone: CloneName);
                _service.SaveSimple("dayweek", di, du, dd);

                // status
                var (sti, stu, std) = Diff(
                    _stSnap, Statuses.ToList(),
                    key: x => x.Id, same: (a, b) => a.Name == b.Name, clone: CloneName);
                _service.SaveSimple("status", sti, stu, std);

                // street
                var (ri, ru, rd) = Diff(
                    _streetSnap, Streets.ToList(),
                    key: x => x.Id, same: (a, b) => a.Name == b.Name && a.AreaId == b.AreaId,
                    clone: CloneStreet);
                _service.SaveStreets(ri, ru, rd);

                // maindiag
                var (mi, mu, md) = DiffMainDiag(_mdSnap, MainDiags.ToList());
                if (mi.Any(x => string.IsNullOrWhiteSpace(x.Id)))
                {
                    System.Windows.MessageBox.Show("У новых диагнозов не заполнен код (ID).");
                    return;   // не вызываем LoadAll — пользователь исправит и сохранит снова
                }
                _service.SaveMainDiags(mi, mu, md);

                LoadAll(); // перезагрузка — обновляем ID и снимки
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        [RelayCommand]
        private void DeleteSelected(object selected)
        {
            if (selected == null) return;

            switch (selected)
            {
                case SpecRow s: Specs.Remove(s); break;
                case NameRow n:
                    // NameRow используется в 4 таблицах — определяем, в какой именно,
                    // по тому, какая коллекция его содержит
                    if (!Categories.Remove(n))
                        if (!TypeCases.Remove(n))
                            if (!DayWeeks.Remove(n))
                                Statuses.Remove(n);
                    break;
                case StreetRow st: Streets.Remove(st); break;
                case MainDiagRow m: MainDiags.Remove(m); break;
            }
        }

        // Утилиты сравнения

        private static (List<T> inserted, List<T> updated, List<T> deleted) Diff<T, TKey>(
            List<T> original, List<T> current,
            Func<T, TKey> key,
            Func<T, T, bool> same,
            Func<T, T> clone)
        {
            var inserted = new List<T>();
            var updated = new List<T>();
            var deleted = new List<T>();

            var origByKey = original.ToDictionary(key);
            var curByKey = current.Where(x => !EqualityComparer<TKey>.Default.Equals(key(x), default)).ToDictionary(key);

            foreach (var c in current)
            {
                var k = key(c);
                if (EqualityComparer<TKey>.Default.Equals(k, default))
                {
                    // Новая строка (у int-ключа Id == 0; у string-ключа — null/пусто)
                    inserted.Add(c);
                }
                else if (origByKey.TryGetValue(k, out var o))
                {
                    if (!same(o, c))
                        updated.Add(c);
                }
            }
            foreach (var o in original)
            {
                var k = key(o);
                if (!curByKey.ContainsKey(k))
                    deleted.Add(o);
            }
            return (inserted, updated, deleted);
        }

        // Для maindiag ключ — string; новая строка имеет пустой/нулевой Id
        private static (List<MainDiagRow>, List<MainDiagRow>, List<MainDiagRow>)
    DiffMainDiag(List<MainDiagRow> original, List<MainDiagRow> current)
        {
            var inserted = new List<MainDiagRow>();
            var updated = new List<MainDiagRow>();
            var deleted = new List<MainDiagRow>();

            var origByKey = original.ToDictionary(x => x.Id);
            var curByKey = current
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .ToDictionary(x => x.Id);

            foreach (var c in current)
            {
                if (string.IsNullOrWhiteSpace(c.Id))
                {
                    inserted.Add(c);       // пустой код — новая строка (требует ввода кода)
                    continue;
                }

                if (origByKey.TryGetValue(c.Id, out var o))
                {
                    if (o.Name != c.Name) updated.Add(c);   // существующая, изменилось имя
                }
                else
                {
                    inserted.Add(c);       // код введён, но в снимке его нет — новая строка
                }
            }

            foreach (var o in original)
                if (!curByKey.ContainsKey(o.Id))
                    deleted.Add(o);        // была в снимке, исчезла из current — удалена

            return (inserted, updated, deleted);
        }

        // Клонирование
        private static SpecRow CloneSpec(SpecRow r) => new() { Id = r.Id, Name = r.Name, VMinutes = r.VMinutes };
        private static NameRow CloneName(NameRow r) => new() { Id = r.Id, Name = r.Name };
        private static StreetRow CloneStreet(StreetRow r) => new() { Id = r.Id, Name = r.Name, AreaId = r.AreaId };
        private static MainDiagRow CloneMainDiag(MainDiagRow r) => new() { Id = r.Id, Name = r.Name };
    }
}