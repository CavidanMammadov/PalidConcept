namespace PalidArt.Admin.BL.Services.Abstracts.External;
public interface IHasher
{
    string Hash(string data);
    bool VerifyHashedData(string data, string hashedData);
}

