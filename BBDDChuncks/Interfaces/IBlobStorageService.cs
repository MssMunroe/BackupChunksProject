using System.Collections.Generic;
using System.Threading.Tasks;

namespace BBDDChuncks.Interfaces
{
    public interface IBlobStorageService
    {
        // Sube un único chunk
        Task UploadChunkAsync(string blobName, byte[] data);

        // Sube un batch de chunks (para no superar el tamaño máximo de batch)
        Task UploadChunksBatchAsync(List<(string blobName, byte[] data)> globalBatch, Guid currentBlobId);

        // Comprueba si un chunk ya existe
        Task<bool> ExistsAsync(string blobName);

        // Descarga un chunk
        Task<byte[]> DownloadChunkAsync(string blobName);
    }
}