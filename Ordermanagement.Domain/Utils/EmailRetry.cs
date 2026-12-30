namespace BabyShop.Domain.Utils;

/// <summary>
/// When an e-mail that was not sent is tried again
/// </summary>
public static class EmailRetry
{
    /// <summary>
    /// After this many tries (about two days) an e-mail counts as failed
    /// </summary>
    public const int MaxAttempts = 50;

    private static readonly TimeSpan[] Delays =
    [
        TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(30), TimeSpan.FromMinutes(2), TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(30),
        TimeSpan.FromHours(1)
    ];

    public static TimeSpan DelayAfter(int attempts) => Delays[Math.Clamp(attempts - 1, 0, Delays.Length - 1)];
}
