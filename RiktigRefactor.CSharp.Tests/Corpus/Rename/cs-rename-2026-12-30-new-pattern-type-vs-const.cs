// ATTACK a C
using System;
class P { const int C = 3; class /*@a*/D { } static void Main() { object o = 3; Console.WriteLine(o is C); Console.WriteLine(o is D); } }
