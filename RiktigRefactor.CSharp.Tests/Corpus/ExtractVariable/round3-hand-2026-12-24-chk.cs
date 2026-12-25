// ATTACK chk V
// ATTACK unchk V
// ATTACK chkconv V
// ATTACK chkneg V
// ATTACK chkstmt V
// ATTACK chkdeep V
// ATTACK chkwhole V
// ATTACK chkcall V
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
            Console.WriteLine(checked(Id(/*[chk*/a * b/*]chk*/)));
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
                Console.WriteLine(unchecked(Id(/*[unchk*/a * b/*]unchk*/)));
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
            Console.WriteLine(checked(Id(/*[chkconv*/(int)big/*]chkconv*/)));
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
            Console.WriteLine(checked(Id(/*[chkneg*/-m/*]chkneg*/)));
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void T_chkstmt(int a, int b, long big, int m)
    {
        try
        {
            checked
            {
                Console.WriteLine(Id(/*[chkstmt*/a * b/*]chkstmt*/));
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
            Console.WriteLine(Id(checked(Id(Id(/*[chkdeep*/a + b/*]chkdeep*/)) + 1)));
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void T_chkwhole(int a, int b, long big, int m)
    {
        try
        {
            Console.WriteLine(Id(/*[chkwhole*/checked(a + b)/*]chkwhole*/));
        }
        catch (OverflowException)
        {
            Console.WriteLine("ovf");
        }
    }
    static void T_chkcall(int a, int b, long big, int m)
    {
        try
        {
            Console.WriteLine(checked(Id(/*[chkcall*/Mul(a, b)/*]chkcall*/) + a));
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
        T_chkneg(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_chkstmt(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_chkdeep(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_chkwhole(int.MaxValue, 2, long.MaxValue, int.MinValue);
        T_chkcall(int.MaxValue, 2, long.MaxValue, int.MinValue);
    }
}
