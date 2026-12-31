// ATTACK a R
// ATTACK b Z
using System;
#region F
class P { static int /*@a*/F() => 1; static void Main() { Console.WriteLine(F()); } }
#endregion
#if Z
class Q { }
#endif
class /*@b*/W { }
