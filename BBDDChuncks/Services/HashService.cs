using System.Security.Cryptography;
using BBDDChuncks.Interfaces;

namespace BBDDChuncks.Services
{
    public class HashService : IHashService
    {
        public string ComputeHash(byte[] data)
        {
            byte[] hash = SHA256.HashData(data);
            return Convert.ToHexString(hash);
        }

        public string ComputeFileHash(string filePath)
        {
            using FileStream fs = File.OpenRead(filePath);
            using SHA256 sha256 = SHA256.Create();

            byte[] hashBytes = sha256.ComputeHash(fs);
            return Convert.ToHexString(hashBytes);
        }
    }
}