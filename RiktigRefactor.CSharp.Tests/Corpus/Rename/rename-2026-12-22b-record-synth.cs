// ATTACK a Equals
// ATTACK b PrintMembers
// ATTACK c GetHashCode
// ATTACK d ToString
// ATTACK e EqualityContract
// ATTACK f Deconstruct
// ATTACK g Equals
// ATTACK h PrintMembers
using System;
using System.Text;
record R(int A, int B)
{
    public virtual bool /*@a*/Same(R? other) => true;
    protected virtual bool /*@b*/Show(StringBuilder sb) { sb.Append("custom"); return true; }
    public int /*@c*/Hash() => 5;
    public string /*@d*/Text() => "text";
    protected virtual Type /*@e*/Contract => typeof(object);
    public void /*@f*/Parts(out int a, out int b) { a = -1; b = -2; }
}
record struct S(int A)
{
    public bool /*@g*/Same(S other) => true;
    private bool /*@h*/Show(StringBuilder sb) { sb.Append("custom"); return true; }
}
class P
{
    static void Main()
    {
        var r = new R(1, 2); var r2 = new R(3, 4);
        Console.WriteLine(r == r2);
        Console.WriteLine(r.Equals(r2));
        Console.WriteLine(r);
        Console.WriteLine(r.GetHashCode() == new R(1, 2).GetHashCode());
        var (a, b) = r;
        Console.WriteLine(a + b);
        Console.WriteLine(new S(1) == new S(2));
        Console.WriteLine(new S(1));
    }
}
