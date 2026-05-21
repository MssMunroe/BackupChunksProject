namespace BBDDChuncks.Interfaces
{
    public interface IEncryptionService
    {
        // Encripta bytes y devuelve bytes encriptados
        byte[] EncryptBytes(byte[] data, byte[] key);

        // Desencripta bytes y devuelve bytes originales
        byte[] DecryptBytes(byte[] encryptedData, byte[] key);
    }
}