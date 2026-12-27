// ATTACK a Value
// ATTACK b HasValue
// ATTACK c TryGetValue
using System;
struct Box { public object /*@a*/Held => "held"; public bool /*@b*/Some => false; public bool /*@c*/Try(out int v) { v = 3; return true; } }
class P { static void Main() { var b = new Box(); Console.WriteLine(b.Held); Console.WriteLine(b is { Some: false }); Console.WriteLine(b is Box); } }
