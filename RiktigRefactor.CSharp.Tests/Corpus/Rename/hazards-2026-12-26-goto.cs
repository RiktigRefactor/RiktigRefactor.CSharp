// ATTACK a end
// ATTACK b start
// ATTACK c @default
using System;
class P { static void Main() { int start = 0; /*@a*/top: start++; if (start < 3) goto top; switch (start) { case 3: goto case 4; case 4: Console.WriteLine("4"); goto /*@b*/fin; default: break; } fin: Console.WriteLine(start); int /*@c*/dd = 3; Console.WriteLine(dd); } }
