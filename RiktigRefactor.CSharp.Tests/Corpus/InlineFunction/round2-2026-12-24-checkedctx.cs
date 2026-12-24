// ATTACK chk -
// ATTACK chk2 -
// ATTACK paren -
// ATTACK bang -
using System;
static class Program
{
    static int Mul(int a, int b) => a * b;
    static int Mul2(int a, int b) => (a * b);
    static int Add(int a, int b) => unchecked(a + b);
    static string Str(object? o) => o!.ToString()!;
    static void Main()
    {
        int big = int.MaxValue;
        try { checked { var r = /*@chk*/Mul(big, 2); Console.WriteLine(r); } } catch (OverflowException) { Console.WriteLine("overflow"); }
        try { checked { var r = /*@chk2*/Mul2(big, 2); Console.WriteLine(r); } } catch (OverflowException) { Console.WriteLine("overflow"); }
        try { checked { var r = /*@paren*/Add(big, 2); Console.WriteLine(r); } } catch (OverflowException) { Console.WriteLine("overflow"); }
        Console.WriteLine(/*@bang*/Str(5).Length);
    }
}
