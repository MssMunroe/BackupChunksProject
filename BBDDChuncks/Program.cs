using BBDDChuncks.Data;
using BBDDChuncks.Helpers;
using BBDDChuncks.Interfaces;
using BBDDChuncks.Services;
using BBDDChuncks.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

try
{
    var host = Host.CreateDefaultBuilder(args)
        .ConfigureAppConfiguration((context, config) =>
        {
            config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        })
        .ConfigureServices((context, services) =>
        {
            var configuration = context.Configuration;

            // Configuración
            services.Configure<ChunkSettings>(configuration.GetSection("ChunkSetting"));
            services.Configure<StorageSettings>(configuration.GetSection("Storage"));
            services.Configure<DatabaseSettings>(configuration.GetSection("Database"));

            // DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(configuration.GetSection("Database").GetValue<string>("ConnectionString"))
            );

            // Servicios
            services.AddScoped<IChunkingService, ChunkingService>();
            services.AddScoped<ICompressionService, CompressionService>();
            services.AddScoped<IEncryptionService, EncryptionService>();
            services.AddScoped<IHashService, HashService>();
            services.AddScoped<IBackupService, BackupService>();
            services.AddScoped<IBlobStorageService, BlobStorageService>();
        })
        .Build();

    // Scope
    using var scope = host.Services.CreateScope();
    var services = scope.ServiceProvider;

    var settings = services.GetRequiredService<IOptions<ChunkSettings>>().Value;
    var backupService = services.GetRequiredService<IBackupService>();
    var db = services.GetRequiredService<AppDbContext>();

    // Crear Restoration Point
    var restorePoint = new RestorationPoint();
    db.RestorationPoint.Add(restorePoint);
    await db.SaveChangesAsync();

    // Recorrer carpetas
    foreach (var source in settings.Paths.SourceFolders)
    {
        var files = Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories);

        foreach (var file in files)
        {
            if (FileFilter.ShouldExclude(file, settings))
                continue;

            Console.WriteLine($"Procesando archivo: {file}");

            // Crear FileVersion
            var fileVersion = new FileVersion
            {
                RestorationPointId = restorePoint.Id,
                FilePath = file,
                Size = new FileInfo(file).Length,
                FileHash = "", // opcional: hash completo
                EncriptionKey = new byte[0], // se actualizará en BackupService
                isCompressed = true
            };

            db.FileVersion.Add(fileVersion);
            await db.SaveChangesAsync();

            // Orquestar todo el backup del archivo
            await backupService.BackupFileAsync(fileVersion);
        }
    }

    Console.WriteLine("Backup completado correctamente.");
}
catch (Exception ex)
{
    Console.WriteLine("[X] ERROR: " + ex);
}