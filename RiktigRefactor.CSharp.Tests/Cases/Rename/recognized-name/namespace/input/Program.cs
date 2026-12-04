using System;

namespace System.Runtime./*|*/Compatibility
{
    class CallerMemberNameAttribute : Attribute
    {
    }
}

class Program
{
    static void Log([System.Runtime.Compatibility.CallerMemberName] string caller = "none") => Console.WriteLine(caller);

    static void Main() => Log();
}
