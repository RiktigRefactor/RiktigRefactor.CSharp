// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Collections.Generic;
class Program
{
    static void Main()
    {
        int x = 1;
        var s = new S(ref x);
        /*[a*/
        Keeper.Poke();
        Console.WriteLine(x);
        /*]a*/
    }
}
static unsafe class Keeper
{
    public static int* saved;
    public static void Poke() => *saved = 99;
    public static int Keep(ref int x) { saved = (int*)Unsafe.AsPointer(ref x); return 0; }
    public static int KeepIn(in int x) { fixed (int* a = &x) saved = a; return 0; }
    public static int KeepOut(out int x) { x = 1; fixed (int* a = &x) saved = a; return 0; }
}
struct S(ref int x) { public int F { get; } = Keeper.Keep(ref x); }
