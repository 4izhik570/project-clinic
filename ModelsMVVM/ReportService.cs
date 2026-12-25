using Npgsql;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MIS_Clinic.ModelsMVVM
{
    public class ReportService : IReportService
    {
        private readonly string _connString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public List<ReportRow> GetMorbidityByMonth(int year, int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);

            var list = new List<ReportRow>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(@"
                SELECT m.ID, m.name, COUNT(*) AS cnt
                FROM visitschedule v
                JOIN maindiag m ON m.ID = v.maindiagID
                WHERE v.maindiagID IS NOT NULL
                  AND v.vfrom >= @from AND v.vfrom < @to
                GROUP BY m.ID, m.name
                ORDER BY cnt DESC, m.name", conn);
            cmd.Parameters.AddWithValue("@from", start);
            cmd.Parameters.AddWithValue("@to", end);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ReportRow
                {
                    DiagId = r.GetString(0),
                    DiagName = r.IsDBNull(1) ? "" : r.GetString(1),
                    Count = r.GetInt32(2)
                });
            }
            return list;
        }
        public void ExportToPdf(string filePath, List<ReportRow> rows, byte[] plotPng,
                       string title, string subtitle)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(12));
                    page.Content().Column(col =>
                    {
                        // ===== Лист 1 =====
                        col.Item().AlignCenter().Text(title).FontSize(18).Bold();
                        col.Item().AlignCenter().PaddingBottom(10).Text(subtitle).FontSize(14).Italic();
                        if (plotPng != null && plotPng.Length > 0)
                            col.Item().AlignCenter().Image(plotPng).FitWidth();
                        else
                            col.Item().AlignCenter().Text("График недоступен").Italic();

                        // ===== Разрыв страницы =====
                        col.Item().PageBreak();

                        // ===== Лист 2 =====
                        col.Item().AlignCenter().Text(title).FontSize(16).Bold();
                        col.Item().AlignCenter().PaddingBottom(10).Text(subtitle).FontSize(12).Italic();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(100);  // Код
                                c.RelativeColumn();     // Диагноз
                                c.ConstantColumn(100);  // Количество
                            });

                            // Заголовок таблицы
                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Код").Bold();
                                header.Cell().Element(CellStyle).Text("Диагноз").Bold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Количество").Bold();
                            });

                            // Строки
                            foreach (var r in rows)
                            {
                                table.Cell().Element(CellStyle).Text(r.DiagId ?? "");
                                table.Cell().Element(CellStyle).Text(r.DiagName ?? "");
                                table.Cell().Element(CellStyle).AlignRight().Text(r.Count.ToString());
                            }

                            static IContainer CellStyle(IContainer c) =>
                                c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4);
                        });
                        page.Footer().AlignCenter().Text(t =>
                        {
                            t.Span("Сформировано: ");
                            t.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                        });
                    });
                    });
                })
            .GeneratePdf(filePath);
        }
    }
}