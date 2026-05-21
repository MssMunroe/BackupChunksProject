namespace BBDDChuncks.Models
{
    public class BackupChunkMap
    {
        public string FileName { get; set; } = ""; //nombre

        public string ChunkHash { get; set; } = ""; //hash del chunk

        public int OrderIndex { get; set; } //orden
    }
}