// ATTACK a Extracted
using System;
class Program
{
    static void Main()
    {
        var x = 1;
        ref int r = ref checked(x);
        Keeper.Store(ref r);
        /*[a*/
        Keeper.Poke();
        Console.WriteLine(x);
        /*]a*/
    }
}
static unsafe class Keeper
{
    static int* saved;
    public static void Store(ref int x) { fixed (int* a = &x) saved = a; }
    public static void Poke() => *saved = 99;
}
