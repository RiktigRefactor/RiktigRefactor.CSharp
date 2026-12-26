// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
/*@a*/if (true) { Console.WriteLine(1); Console.WriteLine(args.Length); }
/*@b*/if (false) { Console.WriteLine(2); } else { int q = 1; Console.WriteLine(q); }
/*@c*/if (false) { Console.WriteLine(3); }
Console.WriteLine(4);
