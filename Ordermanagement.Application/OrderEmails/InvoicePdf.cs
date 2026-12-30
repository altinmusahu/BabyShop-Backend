using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using static BabyShop.Application.OrderEmails.BrandColors;

namespace BabyShop.Application.OrderEmails;

/// <summary>
/// The invoice as an A4 PDF. Positions are in points from the top left corner
/// </summary>
internal sealed partial class InvoicePdf
{
    private const double PageWidth = 595.28;
    private const double PageHeight = 841.89;
    private const double Margin = 48;
    private const double Right = PageWidth - Margin;
    private const double ContentWidth = Right - Margin;
    private const double FooterTop = PageHeight - 78;

    // Right edges of the columns
    private const double QuantityColumn = 322;
    private const double UnitPriceColumn = 408;
    private const double VatColumn = 458;
    private const double TotalColumn = Right - 12;

    private const double NameWidth = 215;

    private readonly OrderEmailView view;
    private readonly OrderEmailTexts texts;
    private readonly PdfDocument document = new();
    private InvoicePen pen;

    private InvoicePdf(OrderEmailView view)
    {
        this.view = view;
        texts = view.Texts;

        document.Info.Title = $"{texts.Invoice} {view.Number}";
        document.Info.Author = Company.LegalName;
        document.Info.CreationDate = view.IssuedAt.UtcDateTime;
        document.Language = $"{view.Language}-CH";

        pen = AddPage();
    }

    public static byte[] Create(OrderEmailView view)
    {
        InvoiceFonts.Register();

        var invoice = new InvoicePdf(view);

        invoice.DrawHeader();
        invoice.DrawTotals(invoice.DrawItems(invoice.DrawAddresses()));
        invoice.DrawFooters();

        using var stream = new MemoryStream();
        invoice.document.Save(stream, false);

        return WithStableIds(stream.ToArray(), view.Number);
    }

    /// <summary>
    /// PDFsharp puts random ids into every file. Resend refuses a repeated try whose content changed, so the same invoice must always
    /// give the same bytes. Every id keeps its length: a PDF refers to its parts by position
    /// </summary>
    private static byte[] WithStableIds(byte[] pdf, string number)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(number));
        var id = Convert.ToHexString(hash.AsSpan(0, 16));
        var uuid = new Guid(hash.AsSpan(0, 16)).ToString();

        // Latin-1 maps every byte to one character and back
        var text = RandomId().Replace(Encoding.Latin1.GetString(pdf), match => match.Length switch
        {
            6 => "AAAAAA",
            36 => uuid,
            _ => id
        });

        return Encoding.Latin1.GetBytes(text);
    }

    [GeneratedRegex("(?<=/(FontName|BaseFont)/)[A-Z]{6}(?=\\+)|(?<=ID>uuid:)[0-9a-f-]{36}(?=</xmpMM)|(?<=/ID\\[<|/ID\\[<[0-9A-F]{32}><)[0-9A-F]{32}(?=>)")]
    private static partial Regex RandomId();

    private InvoicePen AddPage()
    {
        pen?.Dispose();

        var page = document.AddPage();
        page.Width = XUnit.FromPoint(PageWidth);
        page.Height = XUnit.FromPoint(PageHeight);

        return pen = new InvoicePen(XGraphics.FromPdfPage(page));
    }

    private void DrawHeader()
    {
        pen.Box(0, 0, PageWidth, 8, 0, Deep);
        pen.Picture("logo.png", Margin, 40, 138);
        pen.TextRight(texts.Invoice, Right, 36, InvoiceFont.Display, 28);
        pen.TextRight(view.Number, Right, 70, InvoiceFont.Bold, 11, Deep);

        string[] sender = [Company.LegalName, Company.Street, Company.Town, texts.Country["CH"], view.CompanyUid];

        for (var i = 0; i < sender.Length; i++)
            pen.Text(sender[i], Margin, 88 + i * 13, i == 0 ? InvoiceFont.Bold : InvoiceFont.Text, 9, i == 0 ? Encre : Muted);

        var facts = new List<OrderEmailView.Row> { new(texts.InvoiceDate, view.Date), new(texts.PaidOn, view.Date) };

        if (view.PaidWith.Length > 0)
            facts.Add(new OrderEmailView.Row(texts.PaidWith, view.PaidWith));

        for (var i = 0; i < facts.Count; i++)
        {
            pen.TextRight(facts[i].Label, Right - 110, 95 + i * 15, InvoiceFont.Text, 9, Muted);
            pen.TextRight(facts[i].Value, Right, 95 + i * 15, InvoiceFont.Bold, 9);
        }
    }

    private double DrawAddresses()
    {
        const double top = 178;
        const double gap = 16;
        const double width = (ContentWidth - gap) / 2;

        var billing = WrapAddress(view.Billing, width - 32);
        var delivery = WrapAddress(view.Delivery, width - 32);
        var height = 38 + Math.Max(billing.Count, delivery.Count) * 14;

        DrawAddress(texts.BilledTo, billing, Margin, Lilas);
        DrawAddress(texts.DeliveredTo, delivery, Margin + width + gap, TintCoeur);

        return top + height + 26;

        void DrawAddress(string title, List<(string Text, InvoiceFont Font)> lines, double left, string background)
        {
            pen.Box(left, top, width, height, 14, background);
            pen.Text(title, left + 16, top + 13, InvoiceFont.Bold, 8.5, Deep);

            for (var i = 0; i < lines.Count; i++)
                pen.Text(lines[i].Text, left + 16, top + 28 + i * 14, lines[i].Font);
        }
    }

    private List<(string Text, InvoiceFont Font)> WrapAddress(IReadOnlyList<string> lines, double width)
        => lines
            .Select((line, index) => (Text: line, Font: index == 0 ? InvoiceFont.Bold : InvoiceFont.Text))
            .SelectMany(line => pen.Wrap(line.Text, width, line.Font).Select(part => (part, line.Font)))
            .ToList();

    private double DrawTableHead(double top)
    {
        pen.Box(Margin, top, ContentWidth, 26, 13, Encre);
        pen.Text(texts.Description, Margin + 14, top + 7.5, InvoiceFont.Bold, 8.5, White);
        pen.TextRight(texts.Quantity, QuantityColumn, top + 7.5, InvoiceFont.Bold, 8.5, White);
        pen.TextRight(texts.UnitPrice, UnitPriceColumn, top + 7.5, InvoiceFont.Bold, 8.5, White);

        if (view.ShowsVat)
            pen.TextRight(texts.Vat, VatColumn, top + 7.5, InvoiceFont.Bold, 8.5, White);

        pen.TextRight(texts.Amount, TotalColumn, top + 7.5, InvoiceFont.Bold, 8.5, White);

        return top + 34;
    }

    private double DrawItems(double start)
    {
        var y = DrawTableHead(start);

        foreach (var item in view.Items)
        {
            var name = pen.Wrap(item.Name, NameWidth, InvoiceFont.Bold);
            var variant = item.Variant.Length > 0 ? pen.Wrap(item.Variant, NameWidth, InvoiceFont.Text, 9) : [];
            var height = (name.Count + variant.Count) * 13 + 14;

            if (y + height > FooterTop - 10)
            {
                AddPage();
                y = DrawTableHead(Margin);
            }

            for (var i = 0; i < name.Count; i++)
                pen.Text(name[i], Margin + 14, y + i * 13, InvoiceFont.Bold);

            for (var i = 0; i < variant.Count; i++)
                pen.Text(variant[i], Margin + 14, y + (name.Count + i) * 13, InvoiceFont.Text, 9, Muted);

            pen.TextRight(item.Quantity, QuantityColumn, y);
            pen.TextRight(item.UnitPrice, UnitPriceColumn, y);
            pen.TextRight(item.Vat, VatColumn, y, InvoiceFont.Text, 9, Muted);
            pen.TextRight(item.Total, TotalColumn, y, InvoiceFont.Bold);

            y += height;
            pen.Line(Margin, Right, y - 7, Line);
        }

        return y + 8;
    }

    private void DrawTotals(double start)
    {
        const double left = 318;

        var height = view.Totals.Count * 18 + 46 + view.Vat.Count * 14 + 10;
        var y = start;

        if (y + Math.Max(height, 96) > FooterTop - 10)
        {
            AddPage();
            y = Margin;
        }

        var top = y;

        foreach (var row in view.Totals)
        {
            pen.Text(row.Label, left + 14, y, InvoiceFont.Text, 10, Muted);
            pen.TextRight(row.Value, TotalColumn, y, InvoiceFont.Bold);
            y += 18;
        }

        pen.Box(left, y + 2, Right - left, 36, 14, TintSoleil);
        pen.Text(view.TotalLabel, left + 14, y + 12.5, InvoiceFont.Display, 12);
        pen.TextRight(view.Total, TotalColumn, y + 10.5, InvoiceFont.Display, 15);
        y += 46;

        foreach (var row in view.Vat)
        {
            pen.Text(row.Label, left + 14, y, InvoiceFont.Text, 9, Muted);
            pen.TextRight(row.Value, TotalColumn, y, InvoiceFont.Text, 9, Muted);
            y += 14;
        }

        // "PAID" and what it means, to the left of the totals
        var badge = view.IsTest ? texts.Test : texts.Paid;
        pen.Box(Margin, top, pen.Width(badge, InvoiceFont.Bold) + 28, 24, 12, view.IsTest ? Soleil : TintMenthe);
        pen.Text(badge, Margin + 14, top + 5.5, InvoiceFont.Bold, 10, view.IsTest ? Encre : Sapin);

        string[] notes = view.IsTest ? [texts.ReturnsNote] : [texts.PaidNote, texts.ReturnsNote];
        var lines = notes.SelectMany(note => pen.Wrap(note, 256, InvoiceFont.Text, 9)).ToList();

        for (var i = 0; i < lines.Count; i++)
            pen.Text(lines[i], Margin, top + 34 + i * 13, InvoiceFont.Text, 9, Muted);
    }

    private void DrawFooters()
    {
        pen.Dispose();

        for (var i = 0; i < document.PageCount; i++)
        {
            using var footer = new InvoicePen(XGraphics.FromPdfPage(document.Pages[i]));

            footer.Line(Margin, Right, FooterTop, Line);
            footer.Text(texts.Questions, Margin, FooterTop + 12, InvoiceFont.Bold, 9);
            footer.Text($"{Company.Phone} ({texts.Hours})  ·  {Company.Email}  ·  {Company.Website}", Margin, FooterTop + 26, InvoiceFont.Text,
                8.5, Muted);
            footer.Text($"{Company.LegalName}, {Company.Street}, {Company.Town}  ·  {view.CompanyUid}", Margin, FooterTop + 39,
                InvoiceFont.Text, 8.5, Muted);
            footer.TextRight(OrderEmailTexts.Fill(texts.Page, ("page", $"{i + 1}"), ("pages", $"{document.PageCount}")), Right, FooterTop + 39,
                InvoiceFont.Text, 8.5, Muted);
        }
    }
}
