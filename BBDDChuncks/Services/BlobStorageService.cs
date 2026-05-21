using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using BBDDChuncks.Interfaces;
using BBDDChuncks.Settings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace BBDDChuncks.Services
{
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _container;
        private readonly int _uploadBatchSizeBytes;

        public BlobStorageService(IOptions<StorageSettings> options)
        {
            var settings = options.Value;
            _uploadBatchSizeBytes = settings.UploadBatchSizeBytes;

            BlobServiceClient client = new BlobServiceClient(settings.ConnectionString);
            _container = client.GetBlobContainerClient(settings.Container);
            _container.CreateIfNotExists(PublicAccessType.None);
        }

        // Sube un chunk individual
        public async Task UploadChunkAsync(string blobName, byte[] data)
        {
            var blob = _container.GetBlobClient(blobName);

            using var ms = new MemoryStream(data);
            await blob.UploadAsync(ms, overwrite: true);
        }

        // Sube un batch de chunks (para no superar 32 MB)
        public async Task UploadChunksBatchAsync(
            List<(string blobName, byte[] data)> chunksBatch,
            Guid blobIndex)
        {
            string prefix = $"blob_{blobIndex}/";

            foreach (var chunk in chunksBatch)
            {
                var blob = _container.GetBlobClient(prefix + chunk.blobName);

                using var ms = new MemoryStream(chunk.data);
                await blob.UploadAsync(ms, overwrite: true);
            }
        }

        // Comprueba si un blob existe
        public async Task<bool> ExistsAsync(string blobName)
        {
            var blob = _container.GetBlobClient(blobName);
            return await blob.ExistsAsync();
        }

        // Descarga un blob y devuelve sus bytes
        public async Task<byte[]> DownloadChunkAsync(string blobName)
        {
            var blob = _container.GetBlobClient(blobName);

            if (!await blob.ExistsAsync())
                throw new FileNotFoundException($"El blob {blobName} no existe.");

            // Devuelve los bytes del blob
            var result = await blob.DownloadContentAsync();
            return result.Value.Content.ToArray();
        }
    }
}