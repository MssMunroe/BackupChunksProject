namespace BBDDChuncks.Models
{
    public class FileBackup
    {
        public string FileName { get; set; } = ""; //nombre

        public string OriginalPath { get; set; } = ""; //ruta

        public string FullHash { get; set; } = ""; //hash completo

        public long FileSize { get; set; } //tamaño

        public DateTime BackupDate { get; set; } //cuando se hizo

        public List<ChunkInfo> Chunks { get; set; } = new(); //lista de sus chunks
    }
}