using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace NewtonHouse.Api.Documents;

public class ReportCardSubjectPdfDto
{
    public string SubjectName { get; set; }
    public decimal? Mark { get; set; }
    public decimal? Percentage { get; set; }
    public string Letter { get; set; }
    public string TeacherComment { get; set; }
}

public class ReportCardPdfGenerator
{
    public static byte[] Generate(
        string studentName,
        string gradeName,
        string term,
        short academicYear,
        decimal? overallAverage,
        int? overallPosition,
        int? classSize,
        string teacherComment,
        string principalComment,
        List<ReportCardSubjectPdfDto> subjects)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Fonts.Arial));

                // --- HEADER ---
                page.Header().Element(header =>
                {
                    header.Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("Newton House School").FontSize(22).Bold().FontColor(Colors.Teal.Darken2);
                            col.Item().Text($"Academic Report - {term} {academicYear}").FontSize(14).SemiBold();
                        });
                        row.ConstantItem(120).AlignRight().Column(col =>
                        {
                            col.Item().Text("EventDate Printed").FontSize(9).FontColor(Colors.Grey.Medium);
                            col.Item().Text(DateTime.Now.ToString("dd MMM yyyy")).FontSize(11).Bold();
                        });
                    });
                });

                // --- CONTENT ---
                page.Content().PaddingVertical(1, Unit.Centimetre).Column(col =>
                {
                    col.Spacing(15);

                    // Student Info
                    col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text($"Student: {studentName}").Bold();
                            c.Item().Text($"Grade: {gradeName}");
                        });
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text($"Overall Average: {(overallAverage.HasValue ? $"{overallAverage.Value:0.0}%" : "N/A")}").Bold().FontColor(Colors.Teal.Darken2);
                            c.Item().Text($"Position: {(overallPosition.HasValue ? $"{overallPosition}" : "—")} / {(classSize.HasValue ? $"{classSize}" : "—")}");
                        });
                    });

                    // Marks Table
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(4); // Subject
                            columns.RelativeColumn(2); // Mark
                            columns.RelativeColumn(2); // %
                            columns.RelativeColumn(1); // Symbol
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Subject").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Mark").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Percentage").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Symbol").Bold();
                        });

                        foreach (var s in subjects)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(6).Text(s.SubjectName);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(6).Text(s.Mark?.ToString("0.0") ?? "—");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(6).Text(s.Percentage?.ToString("0.0") + "%" ?? "—");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(6).Text(s.Letter ?? GetSymbol(s.Percentage)).Bold();
                        }
                    });

                    // Comments
                    if (!string.IsNullOrWhiteSpace(teacherComment))
                    {
                        col.Item().PaddingTop(10).Text("Class Teacher Comment").FontSize(12).Bold().FontColor(Colors.Teal.Darken2);
                        col.Item().Background(Colors.Grey.Lighten4).Padding(10).Text(teacherComment).Italic();
                    }

                    if (!string.IsNullOrWhiteSpace(principalComment))
                    {
                        col.Item().PaddingTop(10).Text("Principal Comment").FontSize(12).Bold().FontColor(Colors.Teal.Darken2);
                        col.Item().Background(Colors.Grey.Lighten4).Padding(10).Text(principalComment).Italic();
                    }
                });

                // --- FOOTER ---
                page.Footer().AlignCenter().Column(col =>
                {
                    col.Item().Text("This is a computer-generated document. No signature is required.").FontSize(8).FontColor(Colors.Grey.Medium);
                    col.Item().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });
        });

        return document.GeneratePdf();
    }

    private static string GetSymbol(decimal? percentage)
    {
        if (!percentage.HasValue) return "—";
        return percentage.Value switch
        {
            >= 80 => "A",
            >= 70 => "B",
            >= 60 => "C",
            >= 50 => "D",
            >= 40 => "E",
            _ => "F"
        };
    }
}