// ATTACK a -
using System; using System.Runtime.CompilerServices;
class Program
{
    static void Main() => Console.WriteLine(Run());
    static int Run()
    {
        int n = 1;
        var s = new S(ref n);
        return /*@a*/F(n);
    }
    static int F(int n)
    {
        Keeper.Poke();
        return n;
    }
}
static unsafe class Keeper
{
    public static int* saved;
    public static int Poke() { *saved = 99; return 0; }
    public static int Keep(ref int x) { saved = (int*)Unsafe.AsPointer(ref x); return 0; }
}
struct S(ref int x) { public int F = Keeper.Keep(ref x); }
