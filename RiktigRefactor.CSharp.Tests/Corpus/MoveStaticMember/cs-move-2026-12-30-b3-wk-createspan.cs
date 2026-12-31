// ATTACK a System.Runtime.CompilerServices.RuntimeHelpers
using System;
class P
{
    public static ReadOnlySpan<T> /*@a*/CreateSpan<T>(RuntimeFieldHandle h) { Console.WriteLine("CS"); return default; }
    static void Main() { ReadOnlySpan<int> s = new[] { 1, 2, 3 }; Console.WriteLine(s.Length); CreateSpan<int>(default); }
}
namespace System.Runtime.CompilerServices { public static class RuntimeHelpers { public static void InitializeArray(System.Array a, System.RuntimeFieldHandle h) { System.Console.WriteLine("IA"); } } }
