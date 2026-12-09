using System;

namespace System.Runtime./*|*/Compatibility
{
    class CallerMemberNameAttribute : Attribute
    {
    }
}

class Program
{
    static void Log([System.Runtime.Compatibility.CallerMemberName] string caller = "none")
    {
        Console.WriteLine(caller);
        if (caller != "none")
            throw new Exception("caller info supplied: " + caller);
    }

    static void Main() => Log();
}
