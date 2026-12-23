// ATTACK a -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
record Pt(int X, int Y);
static class KS
{
    static bool F(int n, out int v) { v = n; return n >= 0; }
    public static void Run(bool p, bool q, int m, object o)
    {
        /*@a*/if (H.T("a", p || q) && F(m, out var x) && o is int k)
        {
            var pt = new Pt(x, k) with { Y = x + 1 };
            var (px, py) = pt;
            int[] arr = [x, k, .. new[] { px, py }];
            Span<int> sp = stackalloc int[2] { x, k };
            ref int r0 = ref arr[0];
            r0 += sp[1];
            var anon = new { A = x, B = $"{k,3:D2}|{pt}" };
            string sw = (x, k) switch { (0, _) => "zero", ( > 0, var kk) when kk > 1 => "pos" + kk, _ => "other" };
            switch (o)
            {
                case int i when i == x: Console.WriteLine("same"); goto default;
                case string: break;
                default: Console.WriteLine("def"); break;
            }
            foreach (var (i, j) in new[] { (x, k) }) Console.WriteLine(i + j);
            try { checked { x += int.MaxValue; } } catch (OverflowException) { Console.WriteLine("ovf"); } finally { x = 1; }
            using (var ms = new System.IO.MemoryStream()) { ms.WriteByte((byte)x); Console.WriteLine(ms.Length); }
            unsafe { int* ptr = stackalloc int[1]; *ptr = k; Console.WriteLine(*ptr + sizeof(int)); }
            dynamic d = k; Console.WriteLine(d + 1);
            Console.WriteLine(anon + sw + nameof(x) + typeof(Pt).Name + default(int) + arr[^1] + string.Join(",", arr[1..]));
            lock (anon) { x++; }
            for (int i = 0, j = x; i < j; i++, j--) { if (i == 1) continue; Console.WriteLine(i); }
            do { x--; } while (x > 0);
            string? ns = p ? null : "v"; Console.WriteLine(ns?.Length ?? -1); ns ??= "w"; Console.WriteLine(ns!.Length);
        }
    }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            KS.Run(p, q, m, m);
        }
    }
}
