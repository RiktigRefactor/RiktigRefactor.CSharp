using System;
using System.Reflection;
using System.Runtime.InteropServices;

class Program
{
    const string EntryPoint = nameof(strlen);

    [DllImport("c", EntryPoint = EntryPoint, CharSet = CharSet.Ansi)]
    static extern nint /*|*/strlen(string text);

    static void Main()
    {
        NativeLibrary.SetDllImportResolver(typeof(Program).Assembly, LoadCRuntime);
        Console.WriteLine(strlen("abc"));
    }

    static nint LoadCRuntime(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (libraryName != "c")
        {
            return 0;
        }

        if (OperatingSystem.IsWindows())
        {
            return NativeLibrary.Load("msvcrt");
        }

        if (OperatingSystem.IsMacOS())
        {
            return NativeLibrary.Load("libSystem.dylib");
        }

        return NativeLibrary.Load("libc.so.6");
    }
}
