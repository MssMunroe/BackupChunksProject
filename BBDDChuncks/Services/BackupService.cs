using BBDDChuncks.Data;
using BBDDChuncks.Interfaces;
using BBDDChuncks.Models;
using BBDDChuncks.Settings;
using Microsoft.Extensions.Options;

namespace BBDDChuncks.Services
{
    public class BackupService : IBackupService
    {
        private readonly IChunkingService _chunkingService;
        private readonly IBlobStorageService _blobStorage;
        private readonly ChunkSettings _settings;
        private readonly ICompressionService _compression;
        private readonly IEncryptionService _encryption;
        private readonly AppDbContext _db;

        public BackupService(
            IChunkingService chunkingService,
            IBlobStorageService blobStorage,
            ICompressionService compression,
            IEncryptionService encryption,
            AppDbContext db,
            IOptions<ChunkSettings> settings)
        {
            _chunkingService = chunkingService;
            _blobStorage = blobStorage;
            _compression = compression;
            _encryption = encryption;
            _db = db;
            _settings = settings.Value;
        }

        public async Task<List<ChunkInfo>> RunBackupAsync(string filePath)
        {
            Console.WriteLine($"Iniciando backup: {filePath}");

            var (chunks, key) = await _chunkingService.ProcessFileAsync(filePath);
            //fileVersion.EncriptionKey = key;

            // NO subir nada aquí
            return chunks;
        }

        public async Task RestoreBackupAsync(string fileName, string destinationPath, List<ChunkInfo> chunks, byte[] key)
        {
            string outputFile = Path.Combine(destinationPath, fileName);

            using FileStream fs = File.Create(outputFile);

            foreach (var chunk in chunks.OrderBy(c => c.Index))
            {
                byte[] encryptedData = await _blobStorage.DownloadChunkAsync(chunk.BlobPath); 
                byte[] decryptedData = _encryption.DecryptBytes(encryptedData, key);
                byte[] finalData = chunk.IsCompressed ? _compression.Decompress(decryptedData) : decryptedData;
                await fs.WriteAsync(finalData);
            }

            Console.WriteLine($"Archivo restaurado: {outputFile}");
        }

        public async Task BackupFileAsync(FileVersion fileVersion)
        {
            // 1️⃣ Generar chunks + key
            var (chunks, key) = await _chunkingService.ProcessFileAsync(fileVersion.FilePath);
            fileVersion.EncriptionKey = key; // guardar la key en DB

            long currentBatchSize = 0;
            Guid currentBlobId = Guid.NewGuid();
            long currentOffset = 0;
            var batch = new List<(string blobName, byte[] data)>();

            foreach (var chunk in chunks)
            {
                // 2️⃣ Verificar deduplicación
                var existingChunk = await _db.Chunk.FindAsync(chunk.Hash);
                if (existingChunk == null)
                {
                    _db.Chunk.Add(new Chunk
                    {
                        HashBruto = chunk.Hash,
                        BlobId = currentBlobId,
                        FileName = chunk.Hash + ".bin",
                        Offset = currentOffset,
                        StoredSize = chunk.Data!.Length,
                        RefCount = 1
                    });
                }
                else
                {
                    existingChunk.RefCount++;
                }

                // 3️⃣ Relacionar chunk con fileVersion
                _db.FileVersionChunk.Add(new FileVersionChunk
                {
                    FileVersionId = fileVersion.GuidFile,
                    ChunkHash = chunk.Hash,
                    Ordinal = chunk.Index
                });

                // 4️⃣ Preparar batch para subir
                batch.Add((chunk.Hash, chunk.Data!));
                currentBatchSize += chunk.Data!.Length;
                currentOffset += chunk.Data!.Length;

                chunk.Data = null; // liberar memoria

                // 5️⃣ Subir batch si supera tamaño límite
                if (currentBatchSize >= _settings.UploadBatchSizeBytes)
                {
                    await _blobStorage.UploadChunksBatchAsync(batch, currentBlobId);
                    batch.Clear();
                    currentBatchSize = 0;
                    currentBlobId = Guid.NewGuid();
                    currentOffset = 0;
                }
            }

            // 6️⃣ Subir lo que queda
            if (batch.Any())
                await _blobStorage.UploadChunksBatchAsync(batch, currentBlobId);

            await _db.SaveChangesAsync();
        }
    }
}