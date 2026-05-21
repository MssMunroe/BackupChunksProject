namespace BBDDChuncks.Settings
{
    public class ChunkSettings
    {
        public PathSettings Paths { get; set; } = new(); //rutas
        public ChunkingSettings Chunking { get; set; } = new(); //configuracion del chunk
        public CompressionSettings Compression { get; set; } = new(); //como se comprime
        public EncryptionSettings Encryption { get; set; } = new(); //como se encripta
        public FileSettings Files { get; set; } = new(); //conf de los archivos
        public int UploadBatchSizeBytes { get; set; } = 33554432; // 32MB

    }

    public class PathSettings
    {
        public string[] SourceFolders { get; set; } = []; //origen
        public string BackupFolder { get; set; } = ""; //donde se guardará
        public string RestoreOutput { get; set; } = ""; //la de restauración
        public string[] ExcludedPaths { get; set; } = []; // exclusiones
        public string[] ExcludedExtensions { get; set; } = []; // *.log, *.tmp
    }

    public class ChunkingSettings
    {
        public int ChunkSizeBytes { get; set; } //tamaño del chunk
        public bool EnableDeduplication { get; set; } //evitar chuncks repetidos
    }

    public class CompressionSettings
    {
        public string Algorithm { get; set; } = ""; //brotli
        public string Level { get; set; } = ""; //fast
        public double CompressionThreshold { get; set; } //función para decidir si comprimir o no
        public int TestSampleBytes { get; set; } //cantidad de bytes para la prueba
    }

    public class EncryptionSettings
    {
        public string Algorithm { get; set; } = ""; //AES-GCM
        public int KeySizeBytes { get; set; } //32 bytes
        public int IVSizeBytes { get; set; } //12 bytes
        public int TagSizeBytes { get; set; } //16 bytes
    }

    public class FileSettings
    {
        public string[] SkipCompressionExtensions { get; set; } = Array.Empty<string>(); //extensión a ignorar
    }

    public class DatabaseSettings
    {
        public string Provider { get; set; } = ""; //BBDD
        public string ConnectionString { get; set; } = ""; //conexión a la BBDD
    }

    public class StorageSettings //BlobsAzure
    {
        public string Provider { get; set; } = ""; //AzureBlob
        public string ConnectionString { get; set; } = ""; //conexión 
        public string Container { get; set; } = ""; //nombre del contenedor
        public int UploadBatchSizeBytes { get; set; } //tamaño máx. 32mb
    }
}