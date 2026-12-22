using System;
using System.Reflection;
using System.Runtime.InteropServices;

partial class Program
{
    private static partial int /*|*/abs(int number);

    [DllImport("c")]
    private static extern partial int abs(int number);

    static void Main()
    {
        NativeLibrary.SetDllImportResolver(typeof(Program).Assembly, LoadCRuntime);
        if (abs(-3) != 3)
        {
            throw new Exception("The C runtime should return the absolute value.");
        }
    }

    static nint LoadCRuntime(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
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
