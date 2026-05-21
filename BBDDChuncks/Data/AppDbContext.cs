using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BBDDChuncks.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<RestorationPoint> RestorationPoint { get; set; }
        public DbSet<FileVersion> FileVersion { get; set; }
        public DbSet<FileVersionChunk> FileVersionChunk { get; set; }
        public DbSet<Chunk> Chunk { get; set; }

        // Constructor necesario para EF y DI
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FileVersionChunk>()
                .HasKey(fvc => new { fvc.FileVersionId, fvc.Ordinal });

            modelBuilder.Entity<Chunk>()
                .HasIndex(c => c.HashBruto)
                .IsUnique();

            modelBuilder.Entity<FileVersionChunk>()
                .HasOne(fvc => fvc.File)
                .WithMany(f => f.Hashes)
                .HasForeignKey(fvc => fvc.FileVersionId);
        }
    }

    // Cada vez que se hace backup se hace una snapshot

    public class RestorationPoint
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Cada backup tiene su Id único
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string MachineName { get; set; } = Environment.MachineName;
        public string Status { get; set; } = "Iniciado"; // Iniciado, Completado, Error
        public List<FileVersion> FileVersions { get; set; } = new();
    }

    public class FileVersion
    {
        [Key]
        public Guid GuidFile { get; set; } = Guid.NewGuid();
        
        public Guid RestorationPointId { get; set; }
        public string FilePath { get; set; }
        public long Size { get; set; }
        public string FileHash { get; set; }
        public byte[] EncriptionKey { get; set; }
        public bool isCompressed { get; set; }
        public ICollection<FileVersionChunk> Hashes { get; set; } = new List<FileVersionChunk>(); // Lista de hashes
    }

    public class FileVersionChunk
    {
        public Guid FileVersionId { get; set; } // Clave foránea
        public Guid HashId { get; set; } = Guid.NewGuid();
        [StringLength(64)]
        public string ChunkHash { get; set; } // FK a Chunk.HashBruto
        public int Ordinal { get; set; }
        public FileVersion File { get; set; } // Navegación a la tabla de files
    }

    public class Chunk
    {
        internal string BlobPath;

        [Key] // El Hash es el ID natural
        [StringLength(64)]
        public string HashBruto { get; set; }
        public string FileName { get; set; } // Nombre del archivo chunk en disco
        public Guid BlobId { get; set; }
        public long Offset { get; set; } // (posicion del chunk dentro del fichero) Inicio en el blob de Azure
        // Bytes exactos al comprimir el fichero
        public int StoredSize { get; set; } // Tamaño real (Header + Datos + Tag)

        // Solo relevante en el Servidor, el Cliente lo ignora
        // Numero de veces que existe el mismo hash en diferentes versiones del fichero
        public int RefCount { get; set; }

    }

    // El contenedor físico en Azure

/*    public class AzureBlob
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string AzureName { get; set; } // Ejemplo: "bc72...bin" (nombre del contenedor en la nube)
        public long CurrentSize { get; set; } // (tamaño del blob en la nube)
        public bool IsSealed { get; set; } // True si ya llegó a ~32MB

    }*/
}