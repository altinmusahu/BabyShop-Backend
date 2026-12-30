using PdfSharp.Drawing;
using PdfSharp.Fonts;
using static BabyShop.Application.OrderEmails.BrandColors;

namespace BabyShop.Application.OrderEmails;

internal enum InvoiceFont
{
    /// <summary>
    /// Fredoka, for titles and the total. It has fewer letters than Nunito: never for names
    /// </summary>
    Display,

    /// <summary>
    /// Nunito
    /// </summary>
    Text,

    /// <summary>
    /// Nunito Bold
    /// </summary>
    Bold
}

/// <summary>
/// Draws on one page of the invoice. A text's y is the top of its line
/// </summary>
internal sealed class InvoicePen(XGraphics graphics) : IDisposable
{
    public void Dispose() => graphics.Dispose();

    public void Text(string text, double x, double y, InvoiceFont font = InvoiceFont.Text, double size = 10, string color = Encre)
        => graphics.DrawString(Clean(text), InvoiceFonts.Get(font, size), Brush(color), new XPoint(x, y + InvoiceFonts.Ascent(font) * size),
            XStringFormats.BaseLineLeft);

    /// <summary>
    /// Text that ends at x
    /// </summary>
    public void TextRight(string text, double x, double y, InvoiceFont font = InvoiceFont.Text, double size = 10, string color = Encre)
        => Text(text, x - Width(text, font, size), y, font, size, color);

    public double Width(string text, InvoiceFont font = InvoiceFont.Text, double size = 10)
        => text.Length == 0 ? 0 : graphics.MeasureString(Clean(text), InvoiceFonts.Get(font, size), XStringFormats.BaseLineLeft).Width;

    public void Box(double x, double y, double width, double height, double radius, string color)
    {
        if (radius > 0)
            graphics.DrawRoundedRectangle(Brush(color), x, y, width, height, radius * 2, radius * 2);
        else
            graphics.DrawRectangle(Brush(color), x, y, width, height);
    }

    public void Line(double left, double right, double y, string color)
        => graphics.DrawLine(new XPen(XColor.FromArgb(Rgb(color)), 1), left, y, right, y);

    public void Picture(string fileName, double x, double y, double width)
    {
        using var stream = new MemoryStream(EmailAssets.Read(fileName));
        using var image = XImage.FromStream(stream);

        graphics.DrawImage(image, x, y, width, width * image.PixelHeight / image.PixelWidth);
    }

    /// <summary>
    /// Breaks a text into lines that fit, at spaces, or inside a word that is wider than a whole line
    /// </summary>
    public List<string> Wrap(string text, double width, InvoiceFont font = InvoiceFont.Text, double size = 10)
    {
        var lines = new List<string>();
        var line = string.Empty;

        foreach (var word in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).SelectMany(word => BreakWord(word, width, font, size)))
        {
            var longer = line.Length == 0 ? word : $"{line} {word}";

            if (line.Length == 0 || Width(longer, font, size) <= width)
            {
                line = longer;
                continue;
            }

            lines.Add(line);
            line = word;
        }

        lines.Add(line);

        return lines;
    }

    private IEnumerable<string> BreakWord(string word, double width, InvoiceFont font, double size)
    {
        while (word.Length > 1 && Width(word, font, size) > width)
        {
            var length = word.Length - 1;

            while (length > 1 && Width(word[..length], font, size) > width)
                length--;

            // Never between the two halves of one character
            if (length > 1 && char.IsLowSurrogate(word[length]))
                length--;

            yield return word[..length];
            word = word[length..];
        }

        yield return word;
    }

    /// <summary>
    /// The fonts have no narrow space, and control characters print as boxes
    /// </summary>
    private static string Clean(string text)
        => string.Concat(text.Select(c => c is '\u00a0' or '\u202f' || char.IsControl(c) ? ' ' : c));

    private static XSolidBrush Brush(string color) => new(XColor.FromArgb(Rgb(color)));

    private static int Rgb(string color) => unchecked((int)0xff000000) | Convert.ToInt32(color[1..], 16);
}

/// <summary>
/// Gives PDFsharp our own font files: a server has no fonts installed
/// </summary>
internal sealed class InvoiceFonts : IFontResolver
{
    private static readonly object Lock = new();

    public static void Register()
    {
        lock (Lock)
        {
            GlobalFontSettings.FontResolver ??= new InvoiceFonts();
        }
    }

    // Embedded in Unicode, so names like "Jovanović" print correctly
    public static XFont Get(InvoiceFont font, double size) => new(font.ToString(), size, XFontStyleEx.Regular, XPdfFontOptions.UnicodeDefault);

    /// <summary>
    /// Height above the baseline for size 1, from the font files
    /// </summary>
    public static double Ascent(InvoiceFont font) => font == InvoiceFont.Display ? 0.974 : 1.011;

    public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
        => Enum.TryParse<InvoiceFont>(familyName, true, out var font) ? new FontResolverInfo(font.ToString()) : null;

    public byte[]? GetFont(string faceName) => Enum.Parse<InvoiceFont>(faceName) switch
    {
        InvoiceFont.Display => EmailAssets.Read("Fredoka-SemiBold.ttf"),
        InvoiceFont.Bold => EmailAssets.Read("Nunito-Bold.ttf"),
        _ => EmailAssets.Read("Nunito-Regular.ttf")
    };
}
