// ATTACK a Create
// ATTACK b Make
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
[CollectionBuilder(typeof(B), "Create")] class C : List<int> { public int K; } static class B { public static C /*@b*/Create(ReadOnlySpan<int> s) => new C { K = 1 }; public static C /*@a*/Z(int n, ReadOnlySpan<int> s) => new C { K = n }; }
class P { static void Main() { C c = [1]; Console.WriteLine(c.K); } }
