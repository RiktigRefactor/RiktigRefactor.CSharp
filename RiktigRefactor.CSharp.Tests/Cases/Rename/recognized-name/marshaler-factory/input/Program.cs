using System;
using System.Reflection;
using System.Runtime.InteropServices;

class TextMarshaler : ICustomMarshaler
{
    public static ICustomMarshaler /*|*/GetInstance(string cookie) => new TextMarshaler();

    public void CleanUpManagedData(object managed)
    {
    }

    public void CleanUpNativeData(IntPtr native) => Marshal.FreeCoTaskMem(native);

    public int GetNativeDataSize() => -1;

    public IntPtr MarshalManagedToNative(object managed) => Marshal.StringToCoTaskMemUTF8((string)managed);

    public object MarshalNativeToManaged(IntPtr native) => "";
}

class Program
{
    [DllImport("c")]
    static extern nint strlen([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(TextMarshaler))] string text);

    static void Main()
    {
        NativeLibrary.SetDllImportResolver(typeof(Program).Assembly, LoadCRuntime);
        if (strlen("abc") != 3)
        {
            throw new Exception("The C runtime should measure three characters.");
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
