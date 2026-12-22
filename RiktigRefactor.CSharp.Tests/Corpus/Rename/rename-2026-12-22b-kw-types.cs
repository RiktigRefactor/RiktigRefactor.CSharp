// ATTACK a var
// ATTACK b dynamic
// ATTACK c nint
// ATTACK d unmanaged
// ATTACK e notnull
// ATTACK f global
// ATTACK g nameof
// ATTACK h required
// ATTACK i scoped
// ATTACK j file
// ATTACK k record
// ATTACK l async
// ATTACK m partial
// ATTACK n when
// ATTACK o args
// ATTACK p yield
// ATTACK q with
// ATTACK r init
// ATTACK s managed
// ATTACK t allows
// ATTACK u extension
using System;
using /*@f*/G = System.Collections.Generic;
class /*@a*/Num { public int V; public static implicit operator Num(int i) => new Num { V = i * 2 }; public override string ToString() => "Num" + V; }
class /*@b*/Dyn { public string Foo() => "Dyn.Foo"; }
struct /*@c*/NI { public int V; public static implicit operator NI(int i) => new NI { V = -i }; public override string ToString() => "NI" + V; }
interface /*@d*/IM { }
interface /*@e*/IN { }
struct S : IM, IN { }
class /*@g*/NO { }
class /*@h*/Req { }
class /*@i*/Sc { }
class /*@j*/Fi { }
class /*@k*/Rec { }
class /*@l*/As { }
class /*@m*/Pa { }
class /*@n*/Wh { }
class /*@o*/Ar { }
class /*@p*/Yi { }
class /*@q*/Wi { }
class /*@r*/In { }
class /*@s*/Ma { }
class /*@t*/Al { }
class /*@u*/Ex { }
class Gen<T> where T : unmanaged { public string Name => typeof(T).Name; }
class Gen2<T> where T : notnull { public string Name => typeof(T).Name; }
class Holder
{
    public Req? A { get; set; }
    public Sc? B;
    public Fi? C;
    public Rec? D;
    public Pa? E;
    public Yi? F() { return null; }
    public In? G { get; init; }
}
class P
{
    static void Main()
    {
        var x = 5;
        Console.WriteLine(x);
        Num n = 3; Console.WriteLine(n);
        dynamic d = "hello";
        Console.WriteLine(d.Length);
        Dyn d2 = new Dyn(); Console.WriteLine(d2.Foo());
        nint ni = 5; Console.WriteLine(ni);
        NI ni2 = 5; Console.WriteLine(ni2);
        Console.WriteLine(new Gen<S>().Name + new Gen2<S>().Name);
        var l = new G::List<int> { 1 }; Console.WriteLine(l.Count);
        Console.WriteLine(nameof(NO) .Length);
        Console.WriteLine(new Holder().A is null);
    }
}
