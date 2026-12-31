// ATTACK a M
using System;
class P { static void Main() { int i = 0; Action a = () => { M: i++; if (i < 5) goto M; }; /*@a*/L: a(); i++; if (i < 9) goto L; Console.WriteLine(i); } }
