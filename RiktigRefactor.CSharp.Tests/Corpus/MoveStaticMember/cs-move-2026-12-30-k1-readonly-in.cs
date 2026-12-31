// ATTACK a Q
// ATTACK b Q
using System;
struct V { public int N; public void Inc() => N++; public readonly int Get() => N; }
class P { public static V /*@a*/M; public static readonly int /*@b*/C = 4; static void I(ref V v) => v.Inc(); static int G(in int x) { return x; } static void Main() { M.Inc(); I(ref M); M.N += 2; Console.WriteLine(M.Get()); Console.WriteLine(G(C) + G(in C)); } }
class Q { }
