using BBDDChuncks.Settings;

namespace BBDDChuncks.Helpers
{
    public static class FileFilter
    {
        public static bool ShouldExclude(string path, ChunkSettings settings)
        {
            // excluir por ruta
            if (settings.Paths.ExcludedPaths.Any(ex =>
                path.StartsWith(ex, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            // excluir por extensión
            string ext = Path.GetExtension(path);
            if (settings.Paths.ExcludedExtensions
                .Contains(ext, StringComparer.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }
    }
}