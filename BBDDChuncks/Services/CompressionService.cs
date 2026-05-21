using System.IO.Compression;
using BBDDChuncks.Interfaces;

namespace BBDDChuncks.Services
{
    public class CompressionService : ICompressionService
    {
        public bool IsCompressible(FileStream file)
        {
            double compressionThreshold = 0.90;

            byte[] buffer = new byte[65536];
            int bytesRead = file.Read(buffer, 0, buffer.Length);
            if (bytesRead == 0) return false;

            byte[] data = buffer.AsSpan(0, bytesRead).ToArray();

            using MemoryStream ms = new();
            using (BrotliStream brotli = new(ms, CompressionLevel.Fastest, leaveOpen: true))
                brotli.Write(data, 0, data.Length);

            file.Seek(0, SeekOrigin.Begin);
            return ((double)ms.Length / data.Length) < compressionThreshold;
        }

        // Ahora solo trabaja con byte[]
        public byte[] Compress(byte[] data)
        {
            using MemoryStream ms = new();
            using (BrotliStream brotli = new(ms, CompressionLevel.Optimal, leaveOpen: true))
                brotli.Write(data, 0, data.Length);

            return ms.ToArray();
        }

        public byte[] Decompress(byte[] data)
        {
            using MemoryStream input = new(data);
            using MemoryStream output = new();
            using (BrotliStream brotli = new(input, CompressionMode.Decompress))
                brotli.CopyTo(output);

            return output.ToArray();
        }
    }
}