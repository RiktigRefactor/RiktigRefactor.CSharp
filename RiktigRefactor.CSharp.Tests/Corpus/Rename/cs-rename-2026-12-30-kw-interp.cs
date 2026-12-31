// ATTACK a class
// ATTACK b @string
// ATTACK c é
using System;
class P { static void Main() { int /*@a*/a = 1; double /*@b*/b = 2; int /*@c*/c = 3; Console.WriteLine($"{a}{b:0.0}{c,4}{{a}}" + $"""{a:X}{(a > 0 ? b : c)}""" + $@"{a}{b:F1}{nameof(c).Length}"); } }
