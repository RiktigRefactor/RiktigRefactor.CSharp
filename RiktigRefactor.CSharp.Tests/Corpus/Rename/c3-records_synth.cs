// ATTACK a PrintMembers
// ATTACK b Equals
// ATTACK c Deconstruct
// ATTACK d X
// ATTACK e EqualityContract
// ATTACK f GetHashCode
record R(int X, int Y) { protected virtual bool /*@a*/Pm(System.Text.StringBuilder sb) { sb.Append("custom"); return true; } public virtual bool /*@b*/Same(R? o) => true; public void /*@c*/Dec(out int a, out int b) { a = 100; b = 200; } public int /*@d*/Z { get; init; } = 77; protected virtual System.Type /*@e*/Ec => typeof(int); public int /*@f*/Hash() => 1; }
class P { static void Main() { var r = new R(1, 2); System.Console.WriteLine(r); System.Console.WriteLine(r == new R(3, 4)); var (a, b) = r; System.Console.WriteLine(a + b); System.Console.WriteLine(r.Z + r.X + r.GetHashCode() * 0); } }
