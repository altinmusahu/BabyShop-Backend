using static BabyShop.Application.OrderEmails.BrandColors;
using static BabyShop.Application.OrderEmails.EmailHtml;
using static BabyShop.Application.OrderEmails.OrderEmailTexts;

namespace BabyShop.Application.OrderEmails;

/// <summary>
/// The two e-mails of a paid order as HTML
/// </summary>
internal static class OrderEmailHtml
{
    public static string Invoice(OrderEmailView view)
    {
        var t = view.Texts;

        var facts = new List<OrderEmailView.Row> { new(t.InvoiceNumber, view.Number), new(t.PaidOn, view.Date) };

        if (view.PaidWith.Length > 0)
            facts.Add(new OrderEmailView.Row(t.PaidWith, view.PaidWith));

        var factRows = string.Concat(facts.Select(fact =>
            $"""<tr><td style="padding:4px 0;font:400 15px/1.4 {Body};color:{Muted}">{E(fact.Label)}</td><td align="right" style="padding:4px 0;font:700 15px/1.4 {Body};color:{Encre}">{E(fact.Value)}</td></tr>"""));

        var intro = Paragraph(E(Fill(t.InvoiceIntro, ("name", view.FirstName))), "max-width:440px");
        var address = Paragraph($"<strong>{E(t.DeliveredTo)}</strong>", "margin-bottom:4px")
            + Paragraph(string.Join("<br>", view.Delivery.Select(E)), "font-size:15px");
        var questions = Paragraph(
            $"""<strong>{E(t.Questions)}</strong> <a href="{Company.PhoneLink}" style="color:{Deep};white-space:nowrap">{E(Company.Phone)}</a> ({E(t.Hours)})""",
            "font-size:15px");

        return Layout(view.Language, view.CompanyUid,
            footer: t.Footer,
            title: Fill(t.InvoiceSubject, ("number", view.Number)),
            preview: Fill(t.InvoicePreview, ("total", view.Total)),
            band: TintSoleil,
            hero: $"""<h1 class="title" style="margin:0 0 12px;font:600 34px/1.15 {Display};color:{Encre}">{E(t.InvoiceTitle)}</h1>{intro}<p style="margin:20px 0 0"><span style="display:inline-block;padding:9px 18px;border-radius:999px;background:{White};font:700 14px/1.2 {Body};color:{Sapin}">&#10003; {E(t.Paid)} · {E(view.Total)}</span></p>""",
            content: $"""
                {Card(Table(factRows), Lilas, 28)}
                <tr><td class="wide" style="padding:28px 32px 0">{Heading(E(t.YourOrder))}{Table(ItemRows(view, true) + TotalRows(view), "margin-top:8px")}</td></tr>
                {Card(address, TintCoeur, 26)}
                <tr><td class="wide" align="center" style="padding:26px 32px 0">{questions}</td></tr>
                """,
            testNote: view.IsTest ? t.Test : null);
    }

    public static string Thanks(OrderEmailView view, string shopUrl)
    {
        var t = view.Texts;

        var steps = string.Concat(t.Steps.Select((step, index) =>
        {
            var (background, color, mark) = index == 0 ? (Sapin, White, "&#10003;") : (Lilas, Deep, $"{index + 1}");

            return $"""<tr><td width="52" valign="top" style="padding:9px 0"><div style="width:36px;height:36px;border-radius:999px;background:{background};color:{color};font:600 16px/36px {Display};text-align:center">{mark}</div></td><td style="padding:9px 0;font:400 15px/1.5 {Body};color:{Muted}"><strong style="font-size:16px;color:{Encre}">{E(step.Title)}</strong><br>{E(Fill(step.Text, ("method", view.ShippingMethod)))}</td></tr>""";
        }));

        var intro = Paragraph(E(Fill(t.ThanksIntro, ("number", view.Number))), "max-width:460px");
        var contact = Button(Company.PhoneLink, $"{t.Call} · {Company.Phone}", Deep, White) + Button($"mailto:{Company.Email}", t.Write, White, Deep);
        var help = Heading(E(t.HelpTitle), 22) + Paragraph(E(t.HelpBody), "margin:8px 0 18px") + contact
            + Paragraph(E(t.Hours), $"font-size:14px;color:{Muted}");
        var goodbye = Paragraph(E(t.SignOff)) + Paragraph($"<strong>{E(t.Team)}</strong>", "margin-bottom:20px")
            + Button($"{shopUrl}/{view.Language}", t.Visit, Encre, White);

        return Layout(view.Language, view.CompanyUid,
            footer: t.Footer,
            title: Fill(t.ThanksSubject, ("name", view.FirstName)),
            preview: t.ThanksPreview,
            band: TintCoeur,
            hero: $"""<img src="cid:heart" width="76" alt="" style="display:block;margin:0 auto 18px;width:76px;height:auto;border:0"><h1 class="title" style="margin:0 0 12px;font:600 38px/1.1 {Display};color:{Encre}">{E(Fill(t.ThanksTitle, ("name", view.FirstName)))}</h1>{intro}""",
            content: $"""
                <tr><td class="wide" style="padding:28px 32px 0">{Table(steps)}</td></tr>
                <tr><td class="wide" style="padding:24px 32px 0">{Heading(E(t.YourOrder))}{Table(ItemRows(view, false), "margin-top:8px")}</td></tr>
                {Card(help, TintSoleil, 28)}
                <tr><td class="wide" align="center" style="padding:30px 32px 0">{goodbye}</td></tr>
                """,
            testNote: view.IsTest ? t.Test : null);
    }

    private static string ItemRows(OrderEmailView view, bool withPrices)
    {
        const string cell = $"padding:12px 0;border-bottom:1px solid {Line};vertical-align:top;font:400 15px/1.45 {Body};color:{Encre}";

        static string Detail(string text)
            => text.Length > 0 ? $"""<br><span style="color:{Muted};font-size:14px">{E(text)}</span>""" : string.Empty;

        return string.Concat(view.Items.Select(item =>
        {
            var price = Detail(withPrices ? $"{item.Quantity} × {item.UnitPrice}" : string.Empty);
            var end = withPrices ? item.Total : $"× {item.Quantity}";

            return $"""<tr><td style="{cell}"><strong>{E(item.Name)}</strong>{Detail(item.Variant)}{price}</td><td align="right" style="{cell};white-space:nowrap;padding-left:14px"><strong>{E(end)}</strong></td></tr>""";
        }));
    }

    private static string TotalRows(OrderEmailView view)
    {
        const string normal = $"font:400 15px/1.4 {Body};color:{Encre}";
        const string big = $"font:600 20px/1.6 {Display};color:{Encre}";
        const string small = $"font:400 13px/1.4 {Body};color:{Muted}";

        static string Row(OrderEmailView.Row row, string style)
            => $"""<tr><td style="padding:5px 0;{style}">{E(row.Label)}</td><td align="right" style="padding:5px 0;white-space:nowrap;{style}">{E(row.Value)}</td></tr>""";

        return """<tr><td colspan="2" style="height:10px"></td></tr>"""
            + string.Concat(view.Totals.Select(row => Row(row, normal)))
            + Row(new OrderEmailView.Row(view.TotalLabel, view.Total), big)
            + string.Concat(view.Vat.Select(row => Row(row, small)));
    }
}
