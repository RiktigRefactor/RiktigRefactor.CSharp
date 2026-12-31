// ATTACK a capacity
// ATTACK b size
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
[CollectionBuilder(typeof(B), "Create")] class C : List<int> { public int K; } static class B { public static C Create(ReadOnlySpan<int> s) => new C { K = 1 }; public static C Create(int /*@b*/n, ReadOnlySpan<int> s) => new C { K = n }; }
class P { static void Main() { int /*@a*/q = 5; C c = [with(n: q), 1]; Console.WriteLine(c.K); } }
