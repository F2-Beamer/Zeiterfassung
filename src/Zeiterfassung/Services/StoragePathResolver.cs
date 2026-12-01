using System.IO;

namespace Zeiterfassung.Services;

/// <summary>
/// Ermittelt den Datenordner. Standard ist der Ordner neben der EXE.
/// Ist dieser nicht beschreibbar, wird auf %AppData%\Zeiterfassung ausgewichen.
/// </summary>
public sealed class StoragePathResolver
{
    public const string DatabaseFileName = "zeiterfassung.db";
    public const string FolderName = "Zeiterfassung";

    private readonly Lazy<string> _dataDirectory;

    public StoragePathResolver(string exeDirectory, string appDataDirectory, Func<string, bool> isWritable)
    {
        _dataDirectory = new Lazy<string>(() => isWritable(exeDirectory)
            ? exeDirectory
            : Path.Combine(appDataDirectory, FolderName));
    }

    /// <summary>
    /// Liefert den Ordner für Datenbank, Sicherungen und Logs. Er wird beim ersten Zugriff
    /// ermittelt und bleibt danach für die ganze Laufzeit gleich.
    /// </summary>
    public string DataDirectory => _dataDirectory.Value;

    public string DatabasePath => Path.Combine(DataDirectory, DatabaseFileName);

    /// <summary>Produktive Instanz mit echtem Dateisystem.</summary>
    public static StoragePathResolver CreateDefault()
    {
        var exeDirectory = Path.GetDirectoryName(Environment.ProcessPath!)!;
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        return new StoragePathResolver(exeDirectory, appData, IsWritable);
    }

    private static bool IsWritable(string directory)
    {
        try
        {
            Directory.CreateDirectory(directory);
            var probe = Path.Combine(directory, $".write-test-{Guid.NewGuid():N}");
            File.WriteAllText(probe, string.Empty);
            File.Delete(probe);
            return true;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            return false;
        }
    }
}
