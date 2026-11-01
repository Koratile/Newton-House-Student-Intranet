using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using NewtonHouse.Core.Dtos.Consent;

namespace NewtonHouse.Api.Documents;

public class ConsentPdfGenerator
{
    public static byte[] Generate(string studentName, string parentName, ConsentCurrentDto consent, DateTime signedAt, string ipAddress)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12).FontFamily("Arial"));

                // Header
                page.Header().Element(header =>
                {
                    header.Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("Newton House School").FontSize(20).Bold().FontColor(Colors.Teal.Darken2);
                            col.Item().Text("Digital Consent Certificate").FontSize(16).SemiBold();
                            col.Item().Text($"EventDate: {signedAt:yyyy-MM-dd HH:mm}").FontSize(10).FontColor(Colors.Grey.Medium);
                        });
                    });
                });

                // Content
                page.Content().PaddingVertical(1, Unit.Centimetre).Column(col =>
                {
                    col.Spacing(15);

                    col.Item().Text("This document certifies that the following consent has been digitally signed:").Italic();

                    // Details Box
                    col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(15).Column(box =>
                    {
                        box.Spacing(5);
                        box.Item().Text($"Consent EventType: {consent.ConsentName}").Bold();
                        box.Item().Text($"Form Version: {consent.CurrentFormVersion}");
                        box.Item().Text($"Student Name: {studentName}");
                        box.Item().Text($"Signed By: {parentName}");
                    });

                    // Legal Declaration
                    col.Item().PaddingTop(20).Text("Declaration").FontSize(14).Bold().FontColor(Colors.Teal.Darken2);
                    col.Item().Text("By signing this form digitally, I confirm that I have read and understood the contents of this consent form and agree to the terms outlined. I understand that this digital signature is legally binding and replaces the need for a physical signature.").LineHeight(1.5f);

                    // Audit Trail
                    col.Item().PaddingTop(30).Background(Colors.Grey.Lighten4).Padding(10).Column(audit =>
                    {
                        audit.Item().Text($"Digital Audit Trail").FontSize(10).Bold();
                        audit.Item().Text($"IP Address: {ipAddress}").FontSize(9);
                        audit.Item().Text($"Timestamp (UTC): {signedAt:yyyy-MM-ddTHH:mm:ssZ}").FontSize(9);
                        audit.Item().Text($"System: Newton House Intranet").FontSize(9);
                    });
                });

                // Footer
                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Page ");
                    x.CurrentPageNumber();
                    x.Span(" of ");
                    x.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }
}
