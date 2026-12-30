using static BabyShop.Application.OrderEmails.BrandColors;
using static BabyShop.Application.OrderEmails.OrderEmailTexts;

namespace BabyShop.Application.OrderEmails;

/// <summary>
/// The parts every e-mail is made of. Tables and inline styles on purpose: Outlook and Gmail ignore most CSS. Pictures are attached and
/// shown by "cid:", so they appear without loading anything remote
/// </summary>
internal static class EmailHtml
{
    public const string Display = "Fredoka,'Trebuchet MS',Verdana,Arial,sans-serif";
    public const string Body = "Nunito,'Segoe UI',Helvetica,Arial,sans-serif";

    /// <summary>
    /// The page around every e-mail: logo, coloured band, content and the company's details
    /// </summary>
    /// <param name="footer">Why the customer gets this e-mail</param>
    /// <param name="testNote">Shown on top of a test, null for a real one</param>
    public static string Layout(string language, string companyUid, string footer, string title, string preview, string band, string hero,
        string content, string? testNote = null)
    {
        var test = testNote is not null
            ? $"""<tr><td align="center" style="padding:10px;background:{Soleil};font:700 13px/1.4 {Body};color:{Encre}">{E(testNote)}</td></tr>"""
            : string.Empty;

        var page = $"""
            <tr><td align="center" style="padding:28px 12px">
            <table role="presentation" width="600" cellpadding="0" cellspacing="0" border="0" style="width:100%;max-width:600px;background:{White};border-radius:28px;overflow:hidden">
            {test}
            <tr><td align="center" style="padding:30px 32px 26px"><img src="cid:logo" width="168" alt="{Company.Brand}" style="display:block;width:168px;height:auto;border:0"></td></tr>
            <tr><td class="wide" align="center" style="padding:38px 40px 40px;background:{band}">{hero}</td></tr>
            {content}
            <tr><td align="center" style="padding:32px 32px 34px">
            <p style="margin:0 0 6px;font:400 13px/1.6 {Body};color:{Muted}"><strong style="color:{Encre}">{E(Company.LegalName)}</strong> · {E(Company.Street)} · {E(Company.Town)} · {E(OrderEmailTexts.For(language).Country["CH"])}<br>{E(companyUid)} · <a href="mailto:{Company.Email}" style="color:{Deep}">{Company.Email}</a></p>
            <p style="margin:0;font:400 12px/1.6 {Body};color:{Muted}">{E(Fill(footer, ("website", Company.Website)))}</p>
            </td></tr>
            </table>
            </td></tr>
            """;

        return $$$"""
            <!DOCTYPE html>
            <html lang="{{{language}}}">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width,initial-scale=1">
            <meta name="color-scheme" content="light">
            <meta name="supported-color-schemes" content="light">
            <title>{{{E(title)}}}</title>
            <style>@media (max-width:480px){.wide{padding-left:20px!important;padding-right:20px!important}.title{font-size:28px!important}}</style>
            </head>
            <body style="margin:0;padding:0;background:{{{Lilas}}}">
            <div style="display:none;max-height:0;overflow:hidden;opacity:0">{{{E(preview)}}}</div>
            {{{Table(page, $"background:{Lilas}")}}}
            </body>
            </html>
            """;
    }

    public static string Table(string content, string style = "")
        => $"""<table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="border-collapse:separate;{style}">{content}</table>""";

    public static string Paragraph(string html, string style = "")
        => $"""<p style="margin:0;font:400 16px/1.6 {Body};color:{Encre};{style}">{html}</p>""";

    public static string Heading(string html, int size = 20)
        => $"""<h2 style="margin:0;font:600 {size}px/1.25 {Display};color:{Encre}">{html}</h2>""";

    public static string Button(string href, string label, string background, string color)
        => $"""<a href="{E(href)}" style="display:inline-block;margin:0 8px 10px 0;padding:13px 24px;border-radius:999px;background:{background};color:{color};font:700 16px/1.2 {Body};text-decoration:none">{E(label)}</a>""";

    public static string Card(string content, string background, int top)
        => $"""<tr><td style="padding:{top}px 32px 0">{Table($"""<tr><td style="padding:24px;border-radius:22px;background:{background}">{content}</td></tr>""")}</td></tr>""";

    /// <summary>
    /// Encodes a text for HTML. Every value goes through here: names, addresses and products come from people
    /// </summary>
    public static string E(string value)
        => value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&#39;");
}
