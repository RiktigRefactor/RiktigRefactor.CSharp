// ATTACK a R
using System;
class P { static int /*@a*/F() => 1; static void Main() { Console.WriteLine(F());
#if FOO
 F();
#endif
 } }
