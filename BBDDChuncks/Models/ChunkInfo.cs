namespace BBDDChuncks.Models
{
    public class ChunkInfo
    {

        //Información de cada Chunk
        public int Index { get; set; } //orden

        public string Hash { get; set; } = ""; //sha256

        public string BlobPath { get; set; } = ""; //Ruta del blob

        public byte[]? Data { get; set; } // temporal para subir a Blob

        public bool IsCompressed { get; set; } //esta comprimido

        public bool IsEncrypted { get; set; } //esta encriptado

        public long Size { get; set; } //tamaño

        //public string FilePath { get; set; } = ""; //ruta

    }
}