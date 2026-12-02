// Packs the staged release into a .tar.gz with Unix permissions, which the tar of Windows cannot record:
// without them, install.sh and the server would not be executable once extracted on the Pi.
// Usage: dotnet run scripts/pi/CreateTarball.cs -- <staging folder> <archive> <root folder name in the archive>
// File-based apps default to PublishAot, which pulls the ILCompiler package for nothing: this script only runs with dotnet run.
#:property PublishAot=false
using System.Formats.Tar;
using System.IO.Compression;

if (args is not [var source, var archive, var root])
{
    Console.Error.WriteLine("Usage: CreateTarball <staging folder> <archive> <root folder name>");
    return 2;
}

string[] executables = ["install.sh", "kiosk.sh", "PartyGame.Server", "createdump"];
const UnixFileMode Executable = (UnixFileMode)0b111_101_101;
const UnixFileMode Regular = (UnixFileMode)0b110_100_100;

using var output = File.Create(archive);
using var gzip = new GZipStream(output, CompressionLevel.Optimal);
using var tar = new TarWriter(gzip, TarEntryFormat.Pax);

tar.WriteEntry(new PaxTarEntry(TarEntryType.Directory, root + "/") { Mode = Executable });
foreach (var path in Directory.EnumerateFileSystemEntries(source, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
{
    var name = $"{root}/{Path.GetRelativePath(source, path).Replace('\\', '/')}";
    if (Directory.Exists(path))
    {
        tar.WriteEntry(new PaxTarEntry(TarEntryType.Directory, name + "/") { Mode = Executable });
        continue;
    }

    using var content = File.OpenRead(path);
    tar.WriteEntry(new PaxTarEntry(TarEntryType.RegularFile, name)
    {
        Mode = executables.Contains(Path.GetFileName(path)) ? Executable : Regular,
        ModificationTime = File.GetLastWriteTimeUtc(path),
        DataStream = content,
    });
}

return 0;
