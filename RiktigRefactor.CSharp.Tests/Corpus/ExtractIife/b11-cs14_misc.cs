// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
partial class Pc { public partial event Action? Ev; public partial event Action? Ev { add { n++; } remove { n--; } } public int n;
    public void Go() { /*[a*/Ev += null; Ev += null;/*]a*/ Console.WriteLine(n); } }
delegate bool TryP(string s, out int r);
class P {
    static void Main() {
        new Pc().Go();
        /*[b*/TryP tp = (s, out r) => int.TryParse(s, out r); tp("5", out var v); Console.WriteLine(v);/*]b*/
        int[] arr = { 1, 2, 3 }; int k = 2;
        var r1 = /*[c*/arr.Contains(k)/*]c*/; Console.WriteLine(r1);
        var r2 = /*[d*/MemoryExtensions.Contains(arr, k)/*]d*/; Console.WriteLine(r2);
        var r3 = /*[e*/arr.AsSpan().IndexOf(k) + arr.Reverse().First()/*]e*/; Console.WriteLine(r3);
        var r4 = /*[f*/string.Join(",", arr.Reverse())/*]f*/; Console.WriteLine(r4);
        /*[g*/arr.Reverse();/*]g*/ Console.WriteLine(arr[0]);
        var r5 = /*[h*/typeof(Dictionary<,>).Name + nameof(Dictionary<,>.Count) + k/*]h*/; Console.WriteLine(r5);
        string? ns = null; var c = new Cc();
        /*[i*/c.Inner?.Val = k; c.Self?.Val += k; c.Self?.Arr[0] = k;/*]i*/ Console.WriteLine(c.Val + c.Arr[0]);
        var r6 = /*[j*/Tw(arr) + Tw("abc") + Tw([k, k])/*]j*/; Console.WriteLine(r6);
    }
    static int Tw(ReadOnlySpan<int> s) => s.Length; static int Tw(ReadOnlySpan<char> s) => s.Length * 10; static int Tw(IEnumerable<int> s) => 1000;
}
class Cc { public Cc? Inner; public Cc Self => this; public int Val; public int[] Arr = new int[1]; }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
