# :package: BackupChunksProject

BackupChunksProject es un sistema de respaldo seguro y eficiente en C# que permite:
Dividir archivos en chunks encriptados
Crear super-blobs de 32 MB mezclando chunks de varios archivos
Subir los datos a Azure Blob Storage o Azurite

Optimizar almacenamiento usando tier Archive

Registrar cada chunk en SQLite para control de estado


## :rocket: Características principales

- 🗂 Chunking inteligente: bloques de 8 MB por defecto.

- 📦 Super-blobs: combina varios chunks en 32 MB para subirlos más rápido.

- :lock: Seguridad: AES-GCM 256 bits con IV único y hash SHA256 para integridad.

- 📉 Compresión automática: detecta si un chunk se puede comprimir y reduce su tamaño.

- ☁️ Compatibilidad cloud: funciona con Azure Blob Storage y Azurite local.

- 💾 Registro: actualiza SQLite con estado IsUploaded = true por cada chunk subido.


## 🚀 Instalación y uso

1. Clona el repositorio:

> git clone https://github.com/tu-usuario/BackupChunksProject.git

> cd BackupChunksProject

2. Abre el proyecto en Visual Studio o cualquier IDE .NET.

3. Instala el paquete NuGet:

> dotnet add package Azure.Storage.Blobs

4. Crea una carpeta con archivos de prueba, por ejemplo:
	**C:\\BackupTest**

5. Ejecuta el programa:

> dotnet run

Se generará la carpeta Backup con los chunks y super-blobs listos para subir a Azurite o Azure.


## :cloud: Integración con Azurite

1. Instala Azurite:

> npm install -g azurite

> azurite

2. Conecta tu proyecto usando:

> sring connectionString = "UseDevelopmentStorage=true";

Los blobs se pueden subir y configurar en AccessTier = Archive para pruebas locales.


## :lock: Seguridad

- ✅ AES-GCM 256 bits

- 🔑 IV único por chunk

- 📊 Hash SHA256 para garantizar integridad

- ⚠️ Clave local para pruebas (en producción usar Azure Key Vault)


## :star: Próximas mejoras

- Deduplicación automática de chunks para ahorrar almacenamiento.

- Subidas paralelas para acelerar el backup.

- Reconstrucción automática de archivos desde super-blobs.
