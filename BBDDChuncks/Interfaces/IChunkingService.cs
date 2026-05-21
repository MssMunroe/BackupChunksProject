using BBDDChuncks.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BBDDChuncks.Interfaces
{
    public interface IChunkingService
    {
        // Genera la lista de chunks para un archivo, incluyendo compresión y encriptado
        Task<(List<ChunkInfo> chunks, byte[] key)> ProcessFileAsync(string filePath);
    }
}