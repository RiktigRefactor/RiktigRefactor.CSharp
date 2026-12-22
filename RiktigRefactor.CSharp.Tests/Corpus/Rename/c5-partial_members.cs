// ATTACK a Changed
// ATTACK b Make
// ATTACK c n
// ATTACK d Item2
using System;
partial class P { partial event Action /*@a*/E; partial event Action E { add { Console.WriteLine("add"); } remove { } }
  partial P(int /*@c*/x); partial P(int x) { Console.WriteLine("ctor" + x); }
  public partial int /*@d*/Prop { get; } public partial int Prop => 4;
  partial void /*@b*/Hook(int a); 
  static int N() { Console.WriteLine("N"); return 1; }
  static void Main() { var p = new P(x: 2); p.E += () => { }; p.Hook(N()); Console.WriteLine(p.Prop); } }
