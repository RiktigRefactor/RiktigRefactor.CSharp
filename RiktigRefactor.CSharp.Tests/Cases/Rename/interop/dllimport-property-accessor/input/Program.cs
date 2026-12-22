using System;
using System.Runtime.InteropServices;

class Program
{
    static extern int /*|*/answer { [DllImport("missing")] get; }

    static void Main()
    {
        try
        {
            GC.KeepAlive(answer);
        }
        catch (DllNotFoundException)
        {
            // No library has a function named like an accessor on every platform.
        }

        var accessor = typeof(Program).GetProperties((System.Reflection.BindingFlags)(-1))[0].GetMethod!;
        var import = (DllImportAttribute)Attribute.GetCustomAttribute(accessor, typeof(DllImportAttribute))!;
        if (import.EntryPoint != "get_answer")
        {
            throw new Exception("another native function would be called: " + import.EntryPoint);
        }
    }
}
