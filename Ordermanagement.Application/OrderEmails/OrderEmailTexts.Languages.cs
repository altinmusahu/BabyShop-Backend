namespace BabyShop.Application.OrderEmails;

/// <summary>
/// Words of the order e-mails and the invoice, in the shop's four languages. "{…}" are filled in (see Fill)
/// </summary>
public sealed partial record OrderEmailTexts
{
    public required IReadOnlyDictionary<string, string> Country { get; init; }
    public required string Hours { get; init; }
    public required string Invoice { get; init; }
    public required string InvoiceNumber { get; init; }
    public required string InvoiceDate { get; init; }
    public required string PaidOn { get; init; }
    public required string PaidWith { get; init; }
    public required string BilledTo { get; init; }
    public required string DeliveredTo { get; init; }
    public required string Description { get; init; }
    public required string Quantity { get; init; }
    public required string UnitPrice { get; init; }
    public required string Vat { get; init; }
    public required string Amount { get; init; }
    public required string Subtotal { get; init; }
    public required string Shipping { get; init; }
    public required string Free { get; init; }
    public required string Discount { get; init; }
    public required string Voucher { get; init; }
    public required string Total { get; init; }
    public required string VatOf { get; init; }
    public required string VatTotal { get; init; }
    public required string Paid { get; init; }
    public required string PaidNote { get; init; }
    public required string ReturnsNote { get; init; }
    public required string Uid { get; init; }
    public required string Page { get; init; }
    public required string Test { get; init; }
    public required string Questions { get; init; }
    public required string InvoiceSubject { get; init; }
    public required string InvoicePreview { get; init; }
    public required string InvoiceTitle { get; init; }
    public required string InvoiceIntro { get; init; }
    public required string Attached { get; init; }
    public required string ThanksSubject { get; init; }
    public required string ThanksPreview { get; init; }
    public required string ThanksTitle { get; init; }
    public required string ThanksIntro { get; init; }
    public required IReadOnlyList<(string Title, string Text)> Steps { get; init; }
    public required string YourOrder { get; init; }
    public required string HelpTitle { get; init; }
    public required string HelpBody { get; init; }
    public required string Call { get; init; }
    public required string Write { get; init; }
    public required string Visit { get; init; }
    public required string SignOff { get; init; }
    public required string Team { get; init; }
    public required string Footer { get; init; }

    private static readonly Dictionary<string, OrderEmailTexts> ByLanguage = new()
    {
        ["fr"] = new OrderEmailTexts
        {
            Country = new Dictionary<string, string> { ["CH"] = "Suisse", ["LI"] = "Liechtenstein" },
            Hours = "lun–ven, 9 h–17 h",
            Invoice = "Facture",
            InvoiceNumber = "N° de facture",
            InvoiceDate = "Date de la facture",
            PaidOn = "Payée le",
            PaidWith = "Moyen de paiement",
            BilledTo = "Facturé à",
            DeliveredTo = "Livré à",
            Description = "Article",
            Quantity = "Qté",
            UnitPrice = "Prix unitaire",
            Vat = "TVA",
            Amount = "Montant",
            Subtotal = "Sous-total",
            Shipping = "Livraison",
            Free = "Offerte",
            Discount = "Réduction",
            Voucher = "Carte cadeau",
            Total = "Total TVA incluse",
            VatOf = "dont TVA {rate} %",
            VatTotal = "dont TVA",
            Paid = "PAYÉE",
            PaidNote = "Cette facture est entièrement payée. Vous n’avez rien à régler.",
            ReturnsNote = "Retours gratuits pendant 30 jours.",
            Uid = "IDE",
            Page = "Page {page} sur {pages}",
            Test = "TEST – aucun paiement réel",
            Questions = "Une question ?",
            InvoiceSubject = "Votre facture {number}",
            InvoicePreview = "Merci pour votre paiement de {total}. Votre facture est en pièce jointe.",
            InvoiceTitle = "Voici votre facture",
            InvoiceIntro = "Bonjour {name}, nous avons bien reçu votre paiement. Votre facture est jointe à cet e-mail en PDF.",
            Attached = "Facture en pièce jointe",
            ThanksSubject = "Merci pour votre commande, {name} !",
            ThanksPreview = "Nous préparons votre colis avec soin.",
            ThanksTitle = "Merci {name} !",
            ThanksIntro = "Votre commande {number} est confirmée. Merci de nous faire confiance pour accompagner votre famille : nous préparons votre colis avec le plus grand soin.",
            Steps =
            [
                ("Commande reçue", "Votre paiement est confirmé."),
                ("Préparation avec soin", "Nous vérifions et emballons chaque article à la main."),
                ("En route vers vous", "Votre colis part avec : {method}.")
            ],
            YourOrder = "Votre commande",
            HelpTitle = "Nous sommes là pour vous",
            HelpBody = "Une question sur votre commande, une taille ou un produit ? N’hésitez pas à nous appeler ou à nous écrire : une vraie personne vous répond.",
            Call = "Nous appeler",
            Write = "Nous écrire",
            Visit = "Retour à la boutique",
            SignOff = "À très bientôt,",
            Team = "L’équipe babyin",
            Footer = "Vous recevez cet e-mail car vous avez commandé sur {website}."
        },
        ["de"] = new OrderEmailTexts
        {
            Country = new Dictionary<string, string> { ["CH"] = "Schweiz", ["LI"] = "Liechtenstein" },
            Hours = "Mo–Fr, 9–17 Uhr",
            Invoice = "Rechnung",
            InvoiceNumber = "Rechnungsnr.",
            InvoiceDate = "Rechnungsdatum",
            PaidOn = "Bezahlt am",
            PaidWith = "Zahlungsart",
            BilledTo = "Rechnung an",
            DeliveredTo = "Lieferung an",
            Description = "Artikel",
            Quantity = "Menge",
            UnitPrice = "Einzelpreis",
            Vat = "MwSt.",
            Amount = "Betrag",
            Subtotal = "Zwischensumme",
            Shipping = "Lieferung",
            Free = "Gratis",
            Discount = "Rabatt",
            Voucher = "Geschenkkarte",
            Total = "Total inkl. MwSt.",
            VatOf = "davon MwSt. {rate} %",
            VatTotal = "davon MwSt.",
            Paid = "BEZAHLT",
            PaidNote = "Diese Rechnung ist vollständig bezahlt. Sie müssen nichts mehr überweisen.",
            ReturnsNote = "Kostenlose Rückgabe innert 30 Tagen.",
            Uid = "UID",
            Page = "Seite {page} von {pages}",
            Test = "TEST – keine echte Zahlung",
            Questions = "Fragen?",
            InvoiceSubject = "Ihre Rechnung {number}",
            InvoicePreview = "Danke für Ihre Zahlung von {total}. Ihre Rechnung ist angehängt.",
            InvoiceTitle = "Hier ist Ihre Rechnung",
            InvoiceIntro = "Guten Tag {name}, wir haben Ihre Zahlung erhalten. Ihre Rechnung ist dieser E-Mail als PDF angehängt.",
            Attached = "Rechnung im Anhang",
            ThanksSubject = "Danke für Ihre Bestellung, {name}!",
            ThanksPreview = "Wir bereiten Ihr Paket mit Sorgfalt vor.",
            ThanksTitle = "Danke, {name}!",
            ThanksIntro = "Ihre Bestellung {number} ist bestätigt. Danke, dass wir Ihre Familie begleiten dürfen: Wir bereiten Ihr Paket mit grösster Sorgfalt vor.",
            Steps =
            [
                ("Bestellung erhalten", "Ihre Zahlung ist bestätigt."),
                ("Mit Sorgfalt vorbereitet", "Wir prüfen und verpacken jeden Artikel von Hand."),
                ("Unterwegs zu Ihnen", "Ihr Paket reist mit: {method}.")
            ],
            YourOrder = "Ihre Bestellung",
            HelpTitle = "Wir sind für Sie da",
            HelpBody = "Fragen zu Ihrer Bestellung, einer Grösse oder einem Produkt? Rufen Sie uns ungeniert an oder schreiben Sie uns: Ein echter Mensch antwortet Ihnen.",
            Call = "Anrufen",
            Write = "Schreiben",
            Visit = "Zurück zum Shop",
            SignOff = "Bis bald,",
            Team = "Ihr babyin-Team",
            Footer = "Sie erhalten diese E-Mail, weil Sie auf {website} bestellt haben."
        },
        ["it"] = new OrderEmailTexts
        {
            Country = new Dictionary<string, string> { ["CH"] = "Svizzera", ["LI"] = "Liechtenstein" },
            Hours = "lun–ven, 9–17",
            Invoice = "Fattura",
            InvoiceNumber = "N. fattura",
            InvoiceDate = "Data della fattura",
            PaidOn = "Pagata il",
            PaidWith = "Metodo di pagamento",
            BilledTo = "Fatturato a",
            DeliveredTo = "Consegnato a",
            Description = "Articolo",
            Quantity = "Qtà",
            UnitPrice = "Prezzo unitario",
            Vat = "IVA",
            Amount = "Importo",
            Subtotal = "Subtotale",
            Shipping = "Consegna",
            Free = "Gratuita",
            Discount = "Sconto",
            Voucher = "Carta regalo",
            Total = "Totale IVA inclusa",
            VatOf = "di cui IVA {rate} %",
            VatTotal = "di cui IVA",
            Paid = "PAGATA",
            PaidNote = "Questa fattura è interamente pagata. Non deve versare nulla.",
            ReturnsNote = "Resi gratuiti entro 30 giorni.",
            Uid = "IDI",
            Page = "Pagina {page} di {pages}",
            Test = "TEST – nessun pagamento reale",
            Questions = "Domande?",
            InvoiceSubject = "La sua fattura {number}",
            InvoicePreview = "Grazie per il pagamento di {total}. La fattura è in allegato.",
            InvoiceTitle = "Ecco la sua fattura",
            InvoiceIntro = "Buongiorno {name}, abbiamo ricevuto il suo pagamento. La fattura è allegata a questa e-mail in PDF.",
            Attached = "Fattura in allegato",
            ThanksSubject = "Grazie per il suo ordine, {name}!",
            ThanksPreview = "Prepariamo il suo pacco con cura.",
            ThanksTitle = "Grazie {name}!",
            ThanksIntro = "Il suo ordine {number} è confermato. Grazie per la fiducia: è un piacere accompagnare la sua famiglia e prepariamo il suo pacco con la massima cura.",
            Steps =
            [
                ("Ordine ricevuto", "Il suo pagamento è confermato."),
                ("Preparazione con cura", "Controlliamo e imballiamo ogni articolo a mano."),
                ("In viaggio verso di lei", "Il suo pacco parte con: {method}.")
            ],
            YourOrder = "Il suo ordine",
            HelpTitle = "Siamo qui per lei",
            HelpBody = "Una domanda sull’ordine, su una taglia o su un prodotto? Non esiti a chiamarci o a scriverci: le risponde una persona vera.",
            Call = "Chiamarci",
            Write = "Scriverci",
            Visit = "Torna al negozio",
            SignOff = "A presto,",
            Team = "Il team babyin",
            Footer = "Riceve questa e-mail perché ha ordinato su {website}."
        },
        ["en"] = new OrderEmailTexts
        {
            Country = new Dictionary<string, string> { ["CH"] = "Switzerland", ["LI"] = "Liechtenstein" },
            Hours = "Mon–Fri, 9 am–5 pm",
            Invoice = "Invoice",
            InvoiceNumber = "Invoice no.",
            InvoiceDate = "Invoice date",
            PaidOn = "Paid on",
            PaidWith = "Payment method",
            BilledTo = "Billed to",
            DeliveredTo = "Delivered to",
            Description = "Item",
            Quantity = "Qty",
            UnitPrice = "Unit price",
            Vat = "VAT",
            Amount = "Amount",
            Subtotal = "Subtotal",
            Shipping = "Delivery",
            Free = "Free",
            Discount = "Discount",
            Voucher = "Gift card",
            Total = "Total incl. VAT",
            VatOf = "incl. VAT {rate} %",
            VatTotal = "incl. VAT",
            Paid = "PAID",
            PaidNote = "This invoice is paid in full. There is nothing left to pay.",
            ReturnsNote = "Free returns within 30 days.",
            Uid = "UID",
            Page = "Page {page} of {pages}",
            Test = "TEST – no real payment",
            Questions = "Any questions?",
            InvoiceSubject = "Your invoice {number}",
            InvoicePreview = "Thank you for your payment of {total}. Your invoice is attached.",
            InvoiceTitle = "Here is your invoice",
            InvoiceIntro = "Hello {name}, we have received your payment. Your invoice is attached to this e-mail as a PDF.",
            Attached = "Invoice attached",
            ThanksSubject = "Thank you for your order, {name}!",
            ThanksPreview = "We are preparing your parcel with care.",
            ThanksTitle = "Thank you, {name}!",
            ThanksIntro = "Your order {number} is confirmed. Thank you for trusting us to be part of your family’s story: we are preparing your parcel with the greatest care.",
            Steps =
            [
                ("Order received", "Your payment is confirmed."),
                ("Lovingly prepared", "We check and pack every item by hand."),
                ("On its way to you", "Your parcel travels with: {method}.")
            ],
            YourOrder = "Your order",
            HelpTitle = "We’re here for you",
            HelpBody = "A question about your order, a size or a product? Please don’t hesitate to call or write to us: a real person will answer you.",
            Call = "Call us",
            Write = "Write to us",
            Visit = "Back to the shop",
            SignOff = "See you soon,",
            Team = "The babyin team",
            Footer = "You receive this e-mail because you ordered on {website}."
        }
    };
}
