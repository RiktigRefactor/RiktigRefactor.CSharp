// ATTACK a System.Runtime.CompilerServices.RuntimeHelpers
using System;
record R(int A);
class P
{
    public static void /*@a*/EnsureSufficientExecutionStack() { Console.WriteLine("ESES"); }
    static void Main() { Console.WriteLine(new R(1)); EnsureSufficientExecutionStack(); }
}
namespace System.Runtime.CompilerServices { public static class RuntimeHelpers { } }
