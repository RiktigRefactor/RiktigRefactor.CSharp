// ATTACK a <Clone>
// ATTACK b Deconstruct
// ATTACK c Equals
// ATTACK d Y
// ATTACK e PrintMembers
// ATTACK f EqualityContract
using System; using System.Text;
record R(int X) { public string /*@b*/Take(out int x) { x = 9; return ""; } public bool /*@c*/Same(R r) => false; public int /*@d*/Z { get; init; } = 3; bool /*@e*/Append(StringBuilder b) { b.Append("mine"); return true; } Type /*@f*/Contract => typeof(int); }
class /*@a*/Q { }
class P { static void Main() { var r = new R(1); Console.WriteLine(r == new R(1)); Console.WriteLine(new R(1) { Z = 4 }.Equals(r)); } }
