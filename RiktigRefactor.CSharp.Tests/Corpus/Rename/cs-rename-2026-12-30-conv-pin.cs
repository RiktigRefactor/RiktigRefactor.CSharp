// ATTACK a GetPinnableReference
using System;
unsafe class A { int x = 1, y = 2; public ref int GetPinnableReference() => ref x; } unsafe class B : A { int z = 7; public ref int /*@a*/G() => ref z; }
unsafe class P { static void Main() { fixed (int* p = new B()) Console.WriteLine(*p); } }
