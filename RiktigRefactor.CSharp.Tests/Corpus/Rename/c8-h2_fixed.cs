// ATTACK a Pin
// ATTACK b GetPinnableReference
class C { public int v = 1; public ref int /*@a*/GetPinnableReference() => ref v; }
class C2 { public int v = 3; public ref int /*@b*/Pin() => ref v; }
static class X { static int other = 2, other2 = 4; public static ref int GetPinnableReference(this C c) => ref other; public static ref int GetPinnableReference(this C2 c) => ref other2; }
unsafe class P { static void Main() { fixed (int* p = new C()) System.Console.WriteLine(*p); fixed (int* p = new C2()) System.Console.WriteLine(*p); new C2().Pin(); } }
