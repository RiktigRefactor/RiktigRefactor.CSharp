// ATTACK a total
// ATTACK b Do2
// ATTACK c other
// ATTACK d Zz
using System;
partial class C { public partial int Go(int amount); public partial string Nm { get; set; } partial void Hook(int q); public void Run() { Hook(2); Console.WriteLine(Go(amount: 3)); } }
partial class C { public partial int /*@b*/Go(int /*@a*/amt) => amt * 2; string _n = "n"; public partial string /*@d*/Nm { get => _n; set => _n = value; } partial void Hook(int /*@c*/w) => Console.WriteLine(w); }
class P { static void Main() { var c = new C(); c.Run(); c.Nm += "x"; Console.WriteLine(c.Nm); } }
