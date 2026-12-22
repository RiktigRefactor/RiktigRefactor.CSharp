// ATTACK sel -
// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
interface IInc { void Inc(); int Val { get; set; } int this[int i] { get; set; } }
struct S : IInc { public int x; public void Inc() => x++; public int Val { get => x++; set => x = value; } public int this[int i] { get => x++; set => x = value; }
    public override string ToString() => "S" + (x++); public override int GetHashCode() => x++; }
class P {
    static void M<T>(T t) where T : IInc { /*[sel*/t.Inc();/*]sel*/ Console.WriteLine(t); }
    static void M2<T>(T t) where T : IInc { /*[a*/t.Val = 7;/*]a*/ Console.WriteLine(t); }
    static void M3<T>(T t) where T : IInc { var v = /*[b*/t.Val/*]b*/; Console.WriteLine(t); }
    static void M4<T>(T t) where T : IInc { /*[c*/t[0] = 9;/*]c*/ Console.WriteLine(t); }
    static void M5<T>(T t) { var v = /*[d*/t!.ToString()/*]d*/; Console.WriteLine(t); }
    static void M6<T>(T t) { var v = /*[e*/t!.GetHashCode()/*]e*/; Console.WriteLine(t); }
    static void M7<T>(T t) where T : IInc { /*[f*/t.Val++;/*]f*/ Console.WriteLine(t); }
    static void M8<T>(T t) where T : IInc { var v = /*[g*/t?.Val/*]g*/; Console.WriteLine(t); }
    static void M9<T>(T t) where T : IInc { var v = /*[h*/$"{t}"/*]h*/; Console.WriteLine(t); }
    static void Main() { M(new S()); M2(new S()); M3(new S()); M4(new S()); M5(new S()); M6(new S()); M7(new S()); M8(new S()); M9(new S()); }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
