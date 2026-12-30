using BabyShop.Domain.Entities;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Application.OrderEmails.BrandColors;
using static BabyShop.Application.OrderEmails.EmailHtml;

namespace BabyShop.Application.OrderEmails;

/// <summary>
/// "It's back in stock", for customers who asked for it on the product page
/// </summary>
public static class StockAlertEmail
{
    private sealed record Texts(string Subject, string Title, string Intro, string Button, string Note, string Footer);

    private static readonly Dictionary<string, Texts> ByLanguage = new()
    {
        ["fr"] = new Texts(
            "De retour en stock : {product}",
            "De retour en stock !",
            "Vous nous aviez demandé de vous prévenir : cet article est à nouveau disponible.",
            "Voir l’article",
            "Nous ne pouvons pas le réserver : il est disponible jusqu’à épuisement du stock.",
            "Vous recevez cet e-mail car vous avez demandé cette alerte sur {website}. Nous n’en enverrons pas d’autre pour cette demande."),
        ["de"] = new Texts(
            "Wieder an Lager: {product}",
            "Wieder an Lager!",
            "Sie haben uns gebeten, Ihnen Bescheid zu geben: Dieser Artikel ist wieder erhältlich.",
            "Zum Artikel",
            "Wir können ihn nicht reservieren: Er ist erhältlich, solange der Vorrat reicht.",
            "Sie erhalten diese E-Mail, weil Sie diese Benachrichtigung auf {website} angefordert haben. Zu dieser Anfrage folgt keine weitere."),
        ["it"] = new Texts(
            "Di nuovo disponibile: {product}",
            "Di nuovo disponibile!",
            "Ci aveva chiesto di avvisarla: questo articolo è di nuovo disponibile.",
            "Vedi l’articolo",
            "Non possiamo riservarlo: è disponibile fino a esaurimento delle scorte.",
            "Riceve questa e-mail perché ha chiesto questo avviso su {website}. Non ne invieremo altre per questa richiesta."),
        ["en"] = new Texts(
            "Back in stock: {product}",
            "Back in stock!",
            "You asked us to let you know: this item is available again.",
            "See the item",
            "We can’t reserve it for you: it is available while stocks last.",
            "You receive this e-mail because you asked for this alert on {website}. We won’t send another one for this request.")
    };

    public static EmailMessage Compose(StockAlert alert, ShopSettings shop)
    {
        var language = OrderEmailTexts.LanguageFor(alert.Language);
        var texts = ByLanguage[language];
        var variant = alert.ProductVariant;
        var translations = variant.Product.ProductTranslations;

        var name = (translations.FirstOrDefault(t => t.Language == language) ?? translations.FirstOrDefault(t => t.Language == "fr")
            ?? translations.FirstOrDefault())?.Name ?? variant.Barcode;

        var details = string.Join(" · ", new[] { variant.Size, variant.Color }.Where(part => !string.IsNullOrWhiteSpace(part)));
        var title = OrderEmailComposer.OneLine(OrderEmailTexts.Fill(texts.Subject, ("product", name)));

        var item = $"""<strong style="font-size:18px">{E(name)}</strong>""" + (details.Length > 0 ? $"""<br><span style="color:{Muted}">{E(details)}</span>""" : string.Empty);

        var html = Layout(language, $"{OrderEmailTexts.For(language).Uid} {Company.UidFor(language, shop.VatStatus)}",
            footer: texts.Footer,
            title: title,
            preview: texts.Intro,
            band: TintMenthe,
            hero: $"""<h1 class="title" style="margin:0 0 12px;font:600 34px/1.15 {Display};color:{Encre}">{E(texts.Title)}</h1>{Paragraph(E(texts.Intro), "max-width:440px")}""",
            content: $"""
                {Card(Paragraph(item, "text-align:center"), Lilas, 28)}
                <tr><td class="wide" align="center" style="padding:26px 32px 0">{Button($"{shop.Url.TrimEnd('/')}/{language}/p/{variant.ProductId}", texts.Button, Deep, White)}{Paragraph(E(texts.Note), $"margin-top:8px;font-size:14px;color:{Muted}")}</td></tr>
                """);

        return new EmailMessage(alert.Email, Company.Email, title, html, [OrderEmailComposer.Picture("logo")]);
    }
}
