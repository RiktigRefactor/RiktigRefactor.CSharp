// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
static class F{ public static string M(byte b)=>"b"; public static string M(object o)=>"o"; public static string N(byte b, object d)=>"b"; public static string N(object o, object d)=>"o"; } enum E{A,B} class Foo{ public string S; public Foo(object o){S="o";} public Foo(E e){S="e";} } class Goo{ public string S; public Goo(object o){S="o";} public Goo(byte e){S="b";} }
class P
{
    static int Lit() => 0;
    static void Main()
    {
        try { Console.WriteLine(1.5m / /*@a*/Lit()); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
