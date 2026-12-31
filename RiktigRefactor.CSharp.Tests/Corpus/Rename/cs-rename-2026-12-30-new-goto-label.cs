// ATTACK a M
using System;
class P { static void Main() { int i = 0; /*@a*/L: i++; if (i < 3) goto L; M: i++; if (i < 5) goto M; Console.WriteLine(i); } }
