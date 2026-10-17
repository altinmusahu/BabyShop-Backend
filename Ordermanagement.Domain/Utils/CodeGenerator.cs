using System.Security.Cryptography;

namespace BabyShop.Domain.Utils;

/// <summary>
/// Generates random, readable codes for vouchers and gift list links
/// </summary>
public static class CodeGenerator
{
    // No 0/O or 1/I so codes are easy to type
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string Generate(int length) => RandomNumberGenerator.GetString(Alphabet, length);
}
