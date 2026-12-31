// ATTACK a E
// ATTACK b not
// ATTACK c and
using System;
class E1 { } class P { const int /*@a*/K = 3; const int /*@b*/L = 4; const int /*@c*/M = 5; class E { } static void Main() { object o = 3; Console.WriteLine(o is K); Console.WriteLine(o is L or M); Console.WriteLine(o is not L and not M); Console.WriteLine(o is P.L); } }
