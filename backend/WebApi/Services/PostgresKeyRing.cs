using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Npgsql;

namespace WebApi.Services;

public sealed class PostgresKeyRing(string connectionString, string secret) : IXmlRepository
{
    readonly byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes(secret));

    public IReadOnlyCollection<XElement> GetAllElements()
    {
        using var db = new NpgsqlConnection(connectionString);
        db.Open();
        using var cmd = new NpgsqlCommand("SELECT payload FROM kitobx_private.keyring", db);
        using var reader = cmd.ExecuteReader();
        var entries = new List<XElement>();
        using var cipher = new AesGcm(key, 16);
        while (reader.Read())
        {
            var data = reader.GetFieldValue<byte[]>(0);
            var xml = new byte[data.Length - 28];
            cipher.Decrypt(data.AsSpan(0, 12), data.AsSpan(28), data.AsSpan(12, 16), xml);
            entries.Add(XElement.Parse(Encoding.UTF8.GetString(xml)));
        }
        return entries;
    }

    public void StoreElement(XElement element, string friendlyName)
    {
        var xml = Encoding.UTF8.GetBytes(element.ToString(SaveOptions.DisableFormatting));
        var data = new byte[28 + xml.Length];
        RandomNumberGenerator.Fill(data.AsSpan(0, 12));
        using var cipher = new AesGcm(key, 16);
        cipher.Encrypt(data.AsSpan(0, 12), xml, data.AsSpan(28), data.AsSpan(12, 16));
        using var db = new NpgsqlConnection(connectionString);
        db.Open();
        using var cmd = new NpgsqlCommand("INSERT INTO kitobx_private.keyring(payload) VALUES (@payload)", db);
        cmd.Parameters.AddWithValue("payload", data);
        cmd.ExecuteNonQuery();
    }
}
