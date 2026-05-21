using BBDDChuncks.Data;
using BBDDChuncks.Models;

namespace BBDDChuncks.Interfaces
{
    public interface IBackupService
    {
        // Ahora devuelve los chunks generados (no sube nada)
        Task<List<ChunkInfo>> RunBackupAsync(string filePath);

        //Subir a la BBDD
        Task BackupFileAsync(FileVersion fileVersion);

        // Restauración
        Task RestoreBackupAsync(
            string fileName,
            string destinationPath,
            List<ChunkInfo> chunks,
            byte[] key);
    }
}