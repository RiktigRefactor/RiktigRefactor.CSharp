// ATTACK a Q
using System;
record R(int A);
class P
{
    static void Main() { Console.WriteLine(new R(1)); }
}
class Q { }
namespace System.Runtime.CompilerServices { public static class RuntimeHelpers { public static void /*@a*/EnsureSufficientExecutionStack() { Console.WriteLine("ESES"); } } }
