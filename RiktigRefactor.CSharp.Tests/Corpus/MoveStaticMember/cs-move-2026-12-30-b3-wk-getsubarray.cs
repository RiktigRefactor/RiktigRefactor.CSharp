// ATTACK a System.Runtime.CompilerServices.RuntimeHelpers
using System;
class P
{
    public static T[] /*@a*/GetSubArray<T>(T[] a, Range r) { Console.WriteLine("GSA"); return a; }
    static void Main() { Console.WriteLine(GetSubArray(new[] { 1, 2, 3 }, 1..2).Length); }
}
namespace System.Runtime.CompilerServices { public static class RuntimeHelpers { } }
