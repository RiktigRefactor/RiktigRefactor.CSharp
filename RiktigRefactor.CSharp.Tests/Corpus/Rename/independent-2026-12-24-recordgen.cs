// ATTACK a PrintMembers
// ATTACK b EqualityContract
// ATTACK c Deconstruct
// ATTACK d Equals
// ATTACK e B
// ATTACK f ToString
// ATTACK g GetHashCode
using System;
using System.Text;
record R(int A, int B)
{
    protected virtual bool /*@a*/Foo(StringBuilder b) { b.Append("custom"); return true; }
    protected virtual Type /*@b*/Kind => typeof(object);
    public void /*@c*/Split(out int a, out int b) { a = 9; b = 9; }
    public virtual bool /*@d*/Same(R other) => true;
    public int /*@e*/Extra => 5;
    public string /*@f*/Text() => "text";
    public int /*@g*/Hash() => 1;
}
class P
{
    static void Main()
    {
        var r = new R(1, 2);
        var (a, b) = r;
        Console.WriteLine(r + " " + a + b + (r == new R(1, 2)) + r.Extra + r.GetHashCode().GetType().Name);
    }
}
