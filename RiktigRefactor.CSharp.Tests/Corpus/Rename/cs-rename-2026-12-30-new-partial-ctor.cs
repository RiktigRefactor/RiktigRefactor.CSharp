// ATTACK a q
// ATTACK b r
using System;
partial class C { public partial C(int /*@a*/x); public partial event Action E; } partial class C { public partial C(int /*@b*/y) { Console.WriteLine(y); } public partial event Action E { add { } remove { } } }
class P { static void Main() { new C(x: 3); } }
