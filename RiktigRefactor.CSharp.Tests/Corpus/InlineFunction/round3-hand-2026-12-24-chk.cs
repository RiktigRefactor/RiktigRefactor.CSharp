// ATTACK chk -
// ATTACK chkarg -
// ATTACK unchk -
// ATTACK chkarg2 -
using System;
static class Program
{
    static int Id(int x) => x;
    static int Mul(int a, int b) => a * b;
    static int MulC(int a, int b) => checked(a * b);
    static void T_chk(int a, int b, long big, int m)
    {
        try
        {
            Console.WriteLine(checked(Id(/*@chk*/Mul(a, b))));
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void T_chkarg(int a, int b, long big, int m)
    {
        try
        {
            Console.WriteLine(/*@chkarg*/MulC(a, a + b));
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void T_unchk(int a, int b, long big, int m)
    {
        try
        {
            checked
            {
                Console.WriteLine(Id(/*@unchk*/Mul(a, b)));
            }
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void T_chkarg2(int a, int b, long big, int m)
    {
        try
        {
            Console.WriteLine(/*@chkarg2*/MulC(a - a + 1, a + b));
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void Main()
    {
        T_chk(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_chkarg(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_unchk(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_chkarg2(int.MaxValue, 2, long.MaxValue, int.MinValue);
    }
}
