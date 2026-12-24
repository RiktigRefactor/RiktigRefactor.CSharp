// ATTACK a Extracted9
// ATTACK b Extracted9
// ATTACK c Extracted9
// ATTACK d Extracted9
// ATTACK e Extracted9
// ATTACK f Extracted9
// ATTACK g Extracted9
// ATTACK h Extracted9
// ATTACK i Extracted9
// ATTACK j Extracted9
// ATTACK k Extracted9
// ATTACK l Extracted9
// ATTACK m Extracted9
// ATTACK n Extracted9
// ATTACK o Extracted9
// ATTACK q Extracted9
// ATTACK r Extracted9
// ATTACK s Extracted9
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class Celsius(double d) { public double D => d; public static implicit operator Fahrenheit(Celsius c) => new(c.D * 2 + 30); }
class Fahrenheit(double d) { public double D => d; public static implicit operator string(Fahrenheit f) => "F" + f.D; }
class P
{
    static readonly bool on = Environment.ProcessorCount > 0;
    static string Kind(Func<int> f) => "int" + f();
    static string Kind(Func<int?> f) => "int?" + f();
    static string Kind(Func<string> f) => "string" + f();
    static string Conv(Func<Fahrenheit> f, object o) => "F " + f().D;
    static string Conv(Func<string> f, string s) => "S " + f();
    static string Conv2(Func<Fahrenheit> f, object o) => "F " + f().D;
    static string Conv2(Func<string> f, int s) => "S " + f();
    static string Infer<T>(Func<T> f) => typeof(T) + ":" + f();
    static string Infer2<T>(T first, Func<T> f) => typeof(T) + ":" + f();
    static string Run(Func<Task> f) { f().Wait(); return "Func<Task>"; }
    static string Run(Action f) { f(); return "Action"; }
    static string Run<T>(Func<Task<T>> f) => "Func<Task<" + typeof(T) + ">>" + f().Result;
    static void Main()
    {

        var count = 0;
        Console.WriteLine(Kind(() => { /*[a*/if (on) return 1; return 2;/*]a*/ }));
        Console.WriteLine(Kind(() => { /*[b*/if (!on) return null; return 2;/*]b*/ }));
        Console.WriteLine(Conv(() => { /*[c*/if (on) return new Celsius(1); return new Fahrenheit(2);/*]c*/ }, "s"));
        Console.WriteLine(Conv2(() => { /*[d*/if (on) return new Celsius(1); return new Fahrenheit(2);/*]d*/ }, 1));
        Console.WriteLine(Infer(() => { /*[e*/if (!on) return 1; return 2L;/*]e*/ }));
        Console.WriteLine(Infer2((object)"o", () => { /*[f*/if (!on) return 1; return "x";/*]f*/ }));
        Console.WriteLine(Run(async () => { await Task.Yield(); /*[g*/if (on) return; Console.WriteLine("never");/*]g*/ }));
        Console.WriteLine(Run(async () => { await Task.Yield(); /*[h*/if (on) return 5; return 6L;/*]h*/ }));
        Console.WriteLine(Run(() => { /*[i*/if (on) return; Console.WriteLine("never");/*]i*/ }));
        Console.WriteLine(Run(() => { /*[j*/if (!on) return Task.FromResult(1); return Task.FromResult(2);/*]j*/ }));
        var natural = (bool b) => { /*[k*/if (b) return 1; return 2L;/*]k*/ };
        Console.WriteLine(natural.GetType() + " " + natural(on));
        Console.WriteLine(string.Join(",", new[] { 3, 1, 2 }.Select(x => { /*[l*/if (x == 1) return "one"; return x.ToString();/*]l*/ })));
        Console.WriteLine(string.Join(",", new[] { 3, 1, 2 }.OrderBy(x => { /*[m*/if (x == 1) return 10; return x;/*]m*/ })));
        Func<Task<object>> boxed = async () => { await Task.Yield(); /*[n*/if (on) return 1; return "s";/*]n*/ };
        Console.WriteLine(boxed().Result.GetType());
        Func<Func<int>> nested = () => { /*[o*/if (!on) return () => 1; return () => 2;/*]o*/ };
        Console.WriteLine(nested()());
        Func<Func<int>> capturing = () => { /*[q*/if (!on) return () => 1; return () => count++;/*]q*/ };
        Console.WriteLine(capturing()() + capturing()() + count);
        Action<int> anonymous = delegate (int y) { /*[r*/if (y > 0) return; Console.WriteLine("n");/*]r*/ };
        anonymous(1);
        Func<int> thrower = () => { /*[s*/if (on) throw new InvalidOperationException(); return 1;/*]s*/ };
        try { thrower(); } catch (InvalidOperationException) { Console.WriteLine("thrown"); }
    }
}
