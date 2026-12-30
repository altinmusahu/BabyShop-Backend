using System.Text.RegularExpressions;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Services;

namespace BabyShop.Application.OrderEmails;

/// <summary>
/// Makes the e-mails of a paid order, ready to send
/// </summary>
public static partial class OrderEmailComposer
{
    public static EmailMessage Compose(OrderEmailKind kind, Order order, Payment payment, ShopSettings shop)
    {
        var view = OrderEmailView.Create(order, payment, shop.VatStatus);
        var texts = view.Texts;

        return kind switch
        {
            OrderEmailKind.Invoice => new EmailMessage(order.Email, Company.Email,
                Subject(view, OrderEmailTexts.Fill(texts.InvoiceSubject, ("number", view.Number))), OrderEmailHtml.Invoice(view),
                [
                    new EmailAttachment($"{texts.Invoice}-{view.Number}.pdf", "application/pdf", InvoicePdf.Create(view)),
                    Picture("logo")
                ]),
            OrderEmailKind.Thanks => new EmailMessage(order.Email, Company.Email,
                Subject(view, OrderEmailTexts.Fill(texts.ThanksSubject, ("name", view.FirstName))),
                OrderEmailHtml.Thanks(view, shop.Url.TrimEnd('/')), [Picture("logo"), Picture("heart")]),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };
    }

    private static string Subject(OrderEmailView view, string text)
        => OneLine(view.IsTest ? $"[TEST] {text}" : text);

    /// <summary>
    /// A subject is one line, whatever people typed as a name
    /// </summary>
    internal static string OneLine(string text) => LineBreaks().Replace(text, " ");

    internal static EmailAttachment Picture(string name) => new($"{name}.png", "image/png", EmailAssets.Read($"{name}.png"), name);

    [GeneratedRegex(@"\p{Cc}+")]
    private static partial Regex LineBreaks();
}
