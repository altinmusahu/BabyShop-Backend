using System.Collections.Concurrent;

namespace BabyShop.Application.OrderEmails;

/// <summary>
/// Pictures and fonts of the e-mails. They are inside the assembly, so they are present wherever the API runs
/// </summary>
internal static class EmailAssets
{
    private static readonly ConcurrentDictionary<string, byte[]> Cache = new();

    public static byte[] Read(string fileName) => Cache.GetOrAdd(fileName, Load);

    private static byte[] Load(string fileName)
    {
        using var stream = typeof(EmailAssets).Assembly.GetManifestResourceStream($"OrderEmails.{fileName}")
            ?? throw new InvalidOperationException($"The file '{fileName}' is missing in the assembly.");

        using var memory = new MemoryStream();
        stream.CopyTo(memory);

        return memory.ToArray();
    }
}
