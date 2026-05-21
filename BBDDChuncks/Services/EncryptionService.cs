using System.Security.Cryptography;
using BBDDChuncks.Interfaces;

namespace BBDDChuncks.Services
{
    public class EncryptionService : IEncryptionService
    {
        public byte[] EncryptBytes(byte[] plaintext, byte[] key)
        {
            byte[] ciphertext = new byte[plaintext.Length];
            byte[] iv = RandomNumberGenerator.GetBytes(12);
            byte[] tag = new byte[16];

            using (AesGcm aes = new(key))
                aes.Encrypt(iv, plaintext, ciphertext, tag);

            // Concatenamos IV + TAG + ciphertext
            return iv.Concat(tag).Concat(ciphertext).ToArray();
        }

        public byte[] DecryptBytes(byte[] encryptedData, byte[] key)
        {
            int ivLength = 12;
            int tagLength = 16;
            int ciphertextLength = encryptedData.Length - ivLength - tagLength;

            ReadOnlySpan<byte> iv = encryptedData.AsSpan(0, ivLength);
            ReadOnlySpan<byte> tag = encryptedData.AsSpan(ivLength, tagLength);
            ReadOnlySpan<byte> ciphertext = encryptedData.AsSpan(ivLength + tagLength, ciphertextLength);

            byte[] plaintext = new byte[ciphertextLength];
            using (AesGcm aes = new(key))
                aes.Decrypt(iv, ciphertext, tag, plaintext);

            return plaintext;
        }
    }
}