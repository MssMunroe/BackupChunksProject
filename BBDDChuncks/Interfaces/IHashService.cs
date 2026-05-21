namespace BBDDChuncks.Interfaces
{
    public interface IHashService
    {
        // Hash de un array de bytes
        string ComputeHash(byte[] data);

        // Hash de un archivo completo
        string ComputeFileHash(string filePath);
    }
}