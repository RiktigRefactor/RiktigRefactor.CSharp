// ATTACK lam -
// ATTACK locfn -
// ATTACK sel -
// ATTACK lazyq -
// ATTACK loopcap -
// ATTACK fld -
// ATTACK del -
// ATTACK delcmp -
// ATTACK strb -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
class K
{
    int _x = 1;
    static int Tick() { Console.WriteLine("tick"); return 1; }
    static void Noop() { }
    public void Run()
    {
        int x = 1;
        var /*@lam*/v = x + 1;
        Func<int> f = () => v;
        x = 10;
        Console.WriteLine(f());
        var /*@locfn*/w = x + 1;
        int L() => w;
        x = 20;
        Console.WriteLine(L());
        var /*@sel*/s = x + 1;
        var q = new[] { 1, 2 }.Select(e => e + s);
        x = 30;
        Console.WriteLine(q.Sum());
        var /*@lazyq*/z = x + 1;
        var q2 = from e in new[] { 1, 2 } where e < z select e;
        x = 0;
        Console.WriteLine(q2.Count());
        var acts = new List<Func<int>>();
        for (int i = 0; i < 2; i++)
        {
            var /*@loopcap*/j = i * 2;
            acts.Add(() => j);
        }
        Console.WriteLine(acts[0]() + acts[1]());
        var /*@fld*/g = _x + 1;
        _x = 50;
        Console.WriteLine(g);
        Action /*@del*/d = Noop;
        Action? ev = null;
        ev += d;
        ev -= d;
        Console.WriteLine(ev == null);
        Func<int> /*@delcmp*/h = () => x;
        Console.WriteLine(h.Equals(h));
        var /*@strb*/sb = new StringBuilder();
        sb.Append("a");
        Console.WriteLine(sb.Length);
    }
    static void Main() => new K().Run();
}
