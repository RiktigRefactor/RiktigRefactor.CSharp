// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class Bx { public Func<int> F = () => 0; }
ref struct RH { ref readonly int r; public RH(in int x) { r = ref x; } public int V => r; }
ref struct RO { public ref int r; public int V => r; }
struct St { public int V; [UnscopedRef] public ref int Ref() => ref V; }
[InlineArray(2)] struct IA { int e; }
static class X { }


unsafe class P
{
    static int n;
    static bool A() => true;
    static bool Next(out int x) { x = ++n; return true; }
    static bool Reg(out int x, Func<int> f) { x = ++n; fs.Add(f); return true; }
    static List<Func<int>> fs = new();
    static void Add(Func<int> f) => fs.Add(f);
    static bool Hold(Func<int> f) { fs.Add(f); return true; }
    static ref int Id(ref int x) => ref x;
    static void Bump(ref int x) => x += 10;
    static RO Mk([UnscopedRef] out int x) { x = ++n; return new RO { r = ref x }; }
    static bool MkS(out St s) { s = new St { V = ++n }; return true; }
    static bool MkI(out IA s) { s = new IA(); s[0] = ++n; return true; }
    static void Main()
    {

    L:
        /*@a*/if (A() && Next(out var t))
        {
            var q = from z in new[] { 1 } join w in new[] { 1 } on z equals w + t - t select t; Add(q.First);
        }

        if (n < 3) goto L;
        Console.WriteLine(string.Join(",", fs.Select(f => f())));
    }
}
