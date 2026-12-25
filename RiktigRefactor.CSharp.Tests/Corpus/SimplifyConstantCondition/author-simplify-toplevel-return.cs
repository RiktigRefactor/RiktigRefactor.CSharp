// ATTACK a -
using System;
Console.WriteLine(1);
/*@a*/if (false) { return 3; }
throw new InvalidOperationException("e");
