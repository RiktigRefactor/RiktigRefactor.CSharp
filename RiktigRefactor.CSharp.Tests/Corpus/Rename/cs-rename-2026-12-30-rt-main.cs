// ATTACK a Main
using System;
class P { static void Main() { Console.WriteLine(1); new Q().G("a"); } } class Q { public void /*@a*/G(string s) => Console.WriteLine(s); }
