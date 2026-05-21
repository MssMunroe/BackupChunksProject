using BBDDChuncks.Interfaces;
using BBDDChuncks.Models;
using BBDDChuncks.Settings;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;

namespace BBDDChuncks.Services
{
    public class ChunkingService : IChunkingService
    {
        private readonly ICompressionService _compression;
        private readonly IEncryptionService _encryption;
        private readonly IHashService _hash;
        private readonly ChunkSettings _settings;

        public ChunkingService(
            ICompressionService compression,
            IEncryptionService encryption,
            IHashService hash,
            IOptions<ChunkSettings> settings)
        {
            _compression = compression;
            _encryption = encryption;
            _hash = hash;
            _settings = settings.Value;
        }

        public async Task<(List<ChunkInfo> chunks, byte[] key)> ProcessFileAsync(string filePath)
        {
            var chunks = new List<ChunkInfo>();
            using FileStream fs = new(filePath, FileMode.Open);

            int chunkSize = 8 * 1024 * 1024; // 8MB
            byte[] buffer = new byte[chunkSize];
            int bytesRead;
            int index = 0;

            bool shouldCompress = true; // puedes usar tu lógica de compresión aquí
            byte[] key = RandomNumberGenerator.GetBytes(_settings.Encryption.KeySizeBytes); // ejemplo

            while ((bytesRead = fs.Read(buffer, 0, chunkSize)) > 0)
            {
                index++;
                byte[] data = buffer.Take(bytesRead).ToArray();

                // Comprimir antes de hash
                byte[] dataToHash = shouldCompress ? _compression.Compress(data) : data;
                string hash = _hash.ComputeHash(dataToHash);
                data = _encryption.EncryptBytes(dataToHash, key);

                // Encriptar
                byte[] encryptedData = _encryption.EncryptBytes(dataToHash, key);

                chunks.Add(new ChunkInfo
                {
                    Index = index,
                    Hash = hash,
                    Data = encryptedData,
                    IsCompressed = shouldCompress,
                    IsEncrypted = true,
                    Size = bytesRead
                });
            }

            return await Task.FromResult((chunks, key));
        }
    }
}