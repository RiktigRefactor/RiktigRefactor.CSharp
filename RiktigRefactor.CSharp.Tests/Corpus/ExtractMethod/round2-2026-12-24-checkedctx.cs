// ATTACK chk X
// ATTACK chkexpr X
// ATTACK unchk X
using System;
static class Program
{
    static void Main()
    {
        int big = int.MaxValue;
        try { checked { /*[chk*/int r = big * 2;/*]chk*/ Console.WriteLine(r); } } catch (OverflowException) { Console.WriteLine("overflow"); }
        try { checked { int r = /*[chkexpr*/big * 2/*]chkexpr*/; Console.WriteLine(r); } } catch (OverflowException) { Console.WriteLine("overflow"); }
        try { int r = checked(/*[unchk*/big * 2/*]unchk*/ + 1); Console.WriteLine(r); } catch (OverflowException) { Console.WriteLine("overflow"); }
    }
}
