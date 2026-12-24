using System.Buffers.Binary;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Tells how many names a file has on disk. Writing it under one name changes it under all of them.</summary>
public static partial class HardLinks
{
    /// <summary>The number of names, or 1 where the system does not say.</summary>
    public static long CountNamesOf(string path)
    {
        try
        {
            if (OperatingSystem.IsWindows())
            {
                return CountOnWindows(path);
            }

            if (OperatingSystem.IsLinux())
            {
                return CountOnLinux(path);
            }

            return OperatingSystem.IsMacOS() ? CountOnMacOS(path) : 1;
        }
        catch (Exception exception) when (exception is DllNotFoundException or EntryPointNotFoundException)
        {
            return 1;
        }
    }

    static long CountOnWindows(string path)
    {
        const int SizeOfInformation = 52;
        const int OffsetOfNumberOfLinks = 40;
        using var file = File.OpenHandle(path);
        var information = new byte[SizeOfInformation];
        return GetFileInformationByHandle(file, information) ? BinaryPrimitives.ReadUInt32LittleEndian(information.AsSpan(OffsetOfNumberOfLinks)) : 1;
    }

    /// <summary>`statx` has the same layout on every processor, which `stat` does not.</summary>
    static long CountOnLinux(string path)
    {
        const int SizeOfStatx = 256;
        const int OffsetOfNumberOfLinks = 16;
        const int CurrentDirectory = -100;
        const uint NumberOfLinks = 4;
        var information = new byte[SizeOfStatx];
        return Statx(CurrentDirectory, PathAsBytes(path), 0, NumberOfLinks, information) == 0 ? BitConverter.ToUInt32(information, OffsetOfNumberOfLinks) : 1;
    }

    static long CountOnMacOS(string path)
    {
        const int MoreThanSizeOfStat = 256;
        const int OffsetOfNumberOfLinks = 6;
        var information = new byte[MoreThanSizeOfStat];
        var result = RuntimeInformation.ProcessArchitecture == Architecture.X64 ? StatWithLongInodes(PathAsBytes(path), information) : Stat(PathAsBytes(path), information);
        return result == 0 ? BitConverter.ToUInt16(information, OffsetOfNumberOfLinks) : 1;
    }

    static byte[] PathAsBytes(string path) => System.Text.Encoding.UTF8.GetBytes(path + '\0');

    [LibraryImport("kernel32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetFileInformationByHandle(SafeFileHandle file, [Out] byte[] information);

    [LibraryImport("libc", EntryPoint = "statx")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static partial int Statx(int directory, byte[] path, int flags, uint mask, [Out] byte[] information);

    [LibraryImport("libc", EntryPoint = "stat")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static partial int Stat(byte[] path, [Out] byte[] information);

    [LibraryImport("libc", EntryPoint = "stat$INODE64")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static partial int StatWithLongInodes(byte[] path, [Out] byte[] information);
}
