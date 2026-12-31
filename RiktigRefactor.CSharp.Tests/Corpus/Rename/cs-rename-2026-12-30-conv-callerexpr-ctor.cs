// ATTACK a yy
using System;
using System.Runtime.CompilerServices;
class B { public B(int c, [CallerArgumentExpression("c")] string s = "none") => Console.WriteLine(s); public int this[int i, [CallerArgumentExpression("i")] string s = "none"] { get { Console.WriteLine(s); return 1; } } } class D : B { public D(int /*@a*/x) : base(x) { } }
class P { static void Main() { new D(1); int z = 2; _ = new D(3)[z]; } }
