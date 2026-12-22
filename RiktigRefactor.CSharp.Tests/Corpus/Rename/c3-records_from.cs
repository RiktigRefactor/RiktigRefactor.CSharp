// ATTACK a Pm
// ATTACK b Same
// ATTACK c Dec
// ATTACK d Z
record R(int X, int Y) { protected virtual bool /*@a*/PrintMembers(System.Text.StringBuilder sb) { sb.Append("custom"); return true; } public virtual bool /*@b*/Equals(R? o) => true; public override int GetHashCode() => 1; public void /*@c*/Deconstruct(out int a, out int b) { a = 100; b = 200; } public int /*@d*/X { get; init; } = 77; }
class P { static void Main() { var r = new R(1, 2); System.Console.WriteLine(r); System.Console.WriteLine(r == new R(3, 4)); var (a, b) = r; System.Console.WriteLine(a + b); System.Console.WriteLine(r.X); } }
