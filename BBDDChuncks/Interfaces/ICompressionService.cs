namespace BBDDChuncks.Interfaces
{
    public interface ICompressionService
    {
        bool IsCompressible(System.IO.FileStream file);

        // Recibe bytes y devuelve bytes comprimidos
        byte[] Compress(byte[] data);

        // Recibe bytes comprimidos y devuelve bytes descomprimidos
        byte[] Decompress(byte[] data);
    }
}