// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q
// ATTACK h Q
using System;
using L = System.Collections.Generic.List<int>;
using SC = System.Collections;
using Pt = (int X, int Y);
using Arr = int[];
using Str = System.String;
using static System.Math;
using Txt = System.Text;
class P
{
    public static string /*@a*/A() => nameof(L);
    public static string /*@b*/B() => nameof(SC);
    public static string /*@c*/C() { Pt p = (1, 2); return p.X + nameof(Pt) + p; }
    public static string /*@d*/D() { Arr a = new int[2]; return nameof(Arr) + a.Length; }
    public static string /*@e*/E() => nameof(Str) + nameof(Str.Length) + typeof(L).Name;
    public static string /*@f*/F() => nameof(Max) + Max(1, 2) + PI;
    public static string /*@g*/G() => nameof(Txt.StringBuilder) + nameof(Txt) + new Txt.StringBuilder("x");
    public static string /*@h*/H() { L l = new L { 1 }; SC.IList il = l; return l.Count + "" + il.Count + new L().Capacity; }
    static void Main() { Console.WriteLine(A() + B() + C() + D() + E() + F() + G() + H()); }
}
//// FILE Q.cs
class Q { }
