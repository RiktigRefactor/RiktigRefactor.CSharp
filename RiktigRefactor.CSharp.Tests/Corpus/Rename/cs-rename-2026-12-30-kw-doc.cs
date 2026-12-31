// ATTACK a Tot
// ATTACK b yy
using System;
/// <summary><see cref="P.F(int)"/> <c>F</c></summary>
class P { /// <param name="x">x</param>
 static int /*@a*/F(int /*@b*/x) => x; static void Main() { Console.WriteLine(F(1)); } }
