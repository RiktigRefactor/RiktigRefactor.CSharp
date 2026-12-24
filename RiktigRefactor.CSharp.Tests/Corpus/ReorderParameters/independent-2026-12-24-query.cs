// ATTACK a element,key
// ATTACK b result,coll
// ATTACK c ik,ok,inner,res
using System;
class Src
{
    public int V = 7;
    public string /*@a*/GroupBy(Func<Src, int> key, Func<Src, int> element) => key(this) + "/" + element(this);
    public string /*@b*/SelectMany(Func<Src, Src> coll, Func<Src, Src, int> result) => "sm" + result(this, coll(this));
    public string /*@c*/Join(Src inner, Func<Src, int> ok, Func<Src, int> ik, Func<Src, Src, int> res) => ok(this) + "~" + ik(inner);
}
class P
{
    static void Main()
    {
        var s = new Src();
        Console.WriteLine(from x in s group x.V + 1 by x.V);
        Console.WriteLine(from x in s from y in x select x.V - y.V);
        Console.WriteLine(from x in s join y in s on x.V equals y.V * 2 select 1);
    }
}
