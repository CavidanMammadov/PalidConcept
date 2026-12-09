using PalidArt.Admin.BL.Services.Abstracts.External;
using System.Security.Cryptography;
using System.Text;

namespace PalidArt.Admin.BL.Services.Implements.External;
public class Hasher : IHasher
{
    public string Hash(string data)
    {
        string saltedData = "2e365787-ca59-406e-9452-b2d6320cfe66" + data + "f4b8d2e1-3c4a-4e6b-9f1e-8c3d5a7b9e0f";
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(saltedData);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    public bool VerifyHashedData(string data, string hashedData)
    {
        var hashOfInput = Hash(data);
        var result = hashOfInput == hashedData;
        return result;
    }


}