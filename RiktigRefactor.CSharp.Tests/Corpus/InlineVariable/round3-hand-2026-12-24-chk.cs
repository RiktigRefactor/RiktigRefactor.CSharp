// ATTACK chk -
// ATTACK unchk -
// ATTACK chkconv -
// ATTACK chkblock -
// ATTACK chkdeep -
// ATTACK chkuse -
// ATTACK chkneg -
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
            var /*@chk*/v = a * b;
            Console.WriteLine(checked(Id(v)));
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
                var /*@unchk*/v = a * b;
                Console.WriteLine(unchecked(Id(v)));
            }
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void T_chkconv(int a, int b, long big, int m)
    {
        try
        {
            var /*@chkconv*/v = (int)big;
            Console.WriteLine(checked(Id(v)));
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void T_chkblock(int a, int b, long big, int m)
    {
        try
        {
            var /*@chkblock*/v = a * b;
            checked
            {
                Console.WriteLine(Id(v));
            }
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void T_chkdeep(int a, int b, long big, int m)
    {
        try
        {
            var /*@chkdeep*/v = a + b;
            Console.WriteLine(Id(checked(Id(Id(v)) + 1)));
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void T_chkuse(int a, int b, long big, int m)
    {
        try
        {
            var /*@chkuse*/v = a + b;
            Console.WriteLine(checked(v));
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void T_chkneg(int a, int b, long big, int m)
    {
        try
        {
            var /*@chkneg*/v = -m;
            Console.WriteLine(checked(Id(v)));
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void Main()
    {
        T_chk(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_unchk(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_chkconv(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_chkblock(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_chkdeep(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_chkuse(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_chkneg(int.MaxValue, 2, long.MaxValue, int.MinValue);
    }
}
