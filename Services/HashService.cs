using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Godineitor.Services;

public sealed class HashService
{
    public string ComputeHash(string filePath, string algorithmName)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path is required.", nameof(filePath));
        }

        using var stream = File.OpenRead(filePath);
        using var algorithm = CreateAlgorithm(algorithmName);
        var hashBytes = algorithm.ComputeHash(stream);
        return ConvertToHex(hashBytes);
    }

    private static HashAlgorithm CreateAlgorithm(string algorithmName)
    {
        return algorithmName.ToUpperInvariant() switch
        {
            "MD5" => MD5.Create(),
            "SHA1" => SHA1.Create(),
            "SHA256" => SHA256.Create(),
            "SHA384" => SHA384.Create(),
            "SHA512" => SHA512.Create(),
            _ => SHA256.Create()
        };
    }

    private static string ConvertToHex(byte[] bytes)
    {
        var builder = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes)
        {
            builder.Append(b.ToString("x2"));
        }

        return builder.ToString();
    }
}
