// ATTACK b Horiz
using System;
class P { static void Main() { Console.WriteLine(new Q(1)); } }
record Point(int /*@b*/X) { public sealed override string ToString() => "p" + PrintMembers(new()); }
record Q(int Z) : Point(Z);
