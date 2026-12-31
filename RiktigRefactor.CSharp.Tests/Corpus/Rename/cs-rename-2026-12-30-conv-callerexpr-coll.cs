// ATTACK a yy
using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
class B : System.Collections.IEnumerable { public void Add(int c, [CallerArgumentExpression("c")] string s = "none") => Console.WriteLine(s); public System.Collections.IEnumerator GetEnumerator() => null!; }
class P { static void Main() { int /*@a*/x = 1; _ = new B { x }; B b = [x]; } }
