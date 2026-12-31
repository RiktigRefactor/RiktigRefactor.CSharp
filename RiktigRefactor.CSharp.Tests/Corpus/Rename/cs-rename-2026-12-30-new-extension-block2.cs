// ATTACK a M
// ATTACK b get_X
using System;
class C { } static class E { extension(C c) { public void /*@a*/N() => Console.WriteLine("ext"); public int X => 3; } public static int /*@b*/Q(int c) => 4; } static class F { public static void M(this C c) => Console.WriteLine("old"); }
class P { static void Main() { F.M(new C()); new C().N(); Console.WriteLine(new C().X); } }
