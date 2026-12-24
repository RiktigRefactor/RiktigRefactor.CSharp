// ATTACK opstring pulled
// ATTACK opstring2 pulled
// ATTACK opeq pulled
// ATTACK refeq pulled
// ATTACK opconv pulled
// ATTACK addstr pulled
// ATTACK charbool pulled
// ATTACK enumtext pulled
// ATTACK nulltext pulled
// ATTACK objadd pulled
// ATTACK hole pulled
// ATTACK holeobj pulled
// ATTACK holefield pulled
// ATTACK formattable pulled
// ATTACK known pulled
// ATTACK len pulled
// ATTACK empty pulled
// ATTACK bothfail pulled
// ATTACK nullablevalue pulled
// ATTACK indexfail pulled
// ATTACK castfail pulled
// ATTACK checkedfail pulled
// ATTACK purefail pulled
// ATTACK closure pulled
// ATTACK closurepure pulled
// ATTACK pure pulled
// ATTACK pureafterinc pulled
// ATTACK pureafterset pulled
// ATTACK lambda pulled
// ATTACK lambdaset pulled
// ATTACK inlambda pulled
// ATTACK parr pulled
// ATTACK pspan pulled
// ATTACK pseq pulled
// ATTACK plist pulled
// ATTACK arrel pulled
// ATTACK arrel2 pulled
// ATTACK arrel3 pulled
// ATTACK jag pulled
// ATTACK ctor pulled
// ATTACK ctor2 pulled
// ATTACK ctorinit pulled
// ATTACK size pulled
// ATTACK istype pulled
// ATTACK isprop pulled
// ATTACK isdecl pulled
// ATTACK governing pulled
// ATTACK asop pulled
// ATTACK tup pulled
// ATTACK tuple pulled
// ATTACK tupconv pulled
// ATTACK condacc pulled
// ATTACK tupeq pulled
// ATTACK gotocap pulled
// ATTACK itercap pulled
// ATTACK outvar pulled
// ATTACK outarg pulled
// ATTACK outthen pulled
// ATTACK kept pulled
// ATTACK deconvar pulled
// ATTACK limit pulled
// ATTACK named pulled
// ATTACK named2 pulled
// ATTACK named3 pulled
using System;
using System.Collections.Generic;
using System.Linq;
class Op
{
    public static string Trace = "";
    public static string operator +(Op a, string b) { Trace += "op"; return "sum"; }
    public static string operator +(string b, Op a) { Trace += "po"; return "mus"; }
    public static bool operator ==(Op a, Op b) { Trace += "=="; return true; }
    public static bool operator !=(Op a, Op b) { Trace += "!="; return false; }
    public override bool Equals(object o) => true;
    public override int GetHashCode() => 1;
    public static implicit operator int(Op a) { Trace += "conv"; return 3; }
}
class Obj { public string S = "a"; public override string ToString() => S; public string Change() { S += "!"; return S; } }
enum Color { Red, Blue }
static class Program
{
    static string N(string s) { Op.Trace += s; return s; }
    static void Show(params object[] a) => Console.WriteLine(string.Join("|", a) + "  " + Op.Trace);
    static void Span(params ReadOnlySpan<string> a) => Console.WriteLine(string.Join("|", a.ToArray()) + "  " + Op.Trace);
    static void Seq(params IEnumerable<string> a) => Console.WriteLine(string.Join("|", a) + "  " + Op.Trace);
    static void Lst(params List<string> a) => Console.WriteLine(string.Join("|", a) + "  " + Op.Trace);
    static void Two(object a, object b) => Console.WriteLine(a + "/" + b + "  " + Op.Trace);
    static void Fn(Func<int> f, int b) => Console.WriteLine(f() + "/" + b + "  " + Op.Trace);
    static void Try(Action a) { try { a(); } catch (Exception e) { Console.WriteLine(e.GetType().Name + " " + Op.Trace); } }
    static void Main()
    {
        Try(Operators);
        Try(Texts);
        Try(FailBoth);
        Try(FailNullable);
        Try(FailIndex);
        Try(FailCast);
        Try(FailChecked);
        Try(FailPure);
        Try(Closures);
        Try(Arrays);
        Try(Patterns);
        Try(Goto);
        Try(Iter);
        Try(Outs);
        Try(Linq);
        Try(Named);
    }
    static void Operators()
    {
        var o = new Op();
        Two(o + "x", /*[opstring*/N("e")/*]opstring*/);
        Two("x" + o, /*[opstring2*/N("e")/*]opstring2*/);
        Two(o == null, /*[opeq*/N("e")/*]opeq*/);
        Two((object)o == null, /*[refeq*/N("e")/*]refeq*/);
        Two((int)o, /*[opconv*/N("e")/*]opconv*/);
        string s = "s";
        s += /*[addstr*/N("e")/*]addstr*/;
        s = s + 'c' + true + /*[charbool*/N("e")/*]charbool*/;
        s = s + Color.Red + /*[enumtext*/N("e")/*]enumtext*/;
        int? n = 4;
        s = s + n + /*[nulltext*/N("e")/*]nulltext*/;
        object ob = new Obj();
        ob += /*[objadd*/((Obj)ob).Change()/*]objadd*/;
        Two(s, ob);
    }
    static void Texts()
    {
        var o = new Obj();
        string a = "a";
        Two($"{a}{/*[hole*/N("e")/*]hole*/}", 1);
        Two($"{o}{/*[holeobj*/o.Change()/*]holeobj*/}", 1);
        Two($"{o.S}{/*[holefield*/o.Change()/*]holefield*/}", 1);
        FormattableString f = $"{o}{/*[formattable*/o.Change()/*]formattable*/}";
        Two(f.ToString(), 1);
        Two(string.IsNullOrEmpty(a), /*[known*/N("e")/*]known*/);
        Two(a.Length, /*[len*/N("e")/*]len*/);
        Two(string.Empty, /*[empty*/N("e")/*]empty*/);
    }
    static decimal Max = decimal.MaxValue;
    static void FailBoth()
    {
        decimal d = Max;
        int zero = 0;
        Two(d + d, /*[bothfail*/1 / zero/*]bothfail*/);
    }
    static void FailNullable()
    {
        int? n = null;
        Two(n.Value, /*[nullablevalue*/N("e")/*]nullablevalue*/);
    }
    static void FailIndex()
    {
        string s = "ab";
        int zero = 0;
        Two(s[5], /*[indexfail*/1 % zero/*]indexfail*/);
    }
    static void FailCast()
    {
        object s = "ab";
        Two((Op)s, /*[castfail*/N("e")/*]castfail*/);
    }
    static void FailChecked()
    {
        int m = int.MaxValue;
        checked
        {
            Two(m + 1, /*[checkedfail*/N("e")/*]checkedfail*/);
        }
    }
    static void FailPure()
    {
        string z = null;
        Two(N("x"), /*[purefail*/z.Length/*]purefail*/);
    }
    static void Closures()
    {
        int i = 1, j = 1;
        Func<int> bump = () => ++i;
        Two(i, /*[closure*/bump()/*]closure*/);
        Two(bump(), /*[closurepure*/i * 2/*]closurepure*/);
        Two(bump(), /*[pure*/j * 2 + 1/*]pure*/);
        Two(j++, /*[pureafterinc*/j * 2/*]pureafterinc*/);
        Two(j = 7, /*[pureafterset*/j * 2/*]pureafterset*/);
        Fn(() => j, /*[lambda*/N("e").Length/*]lambda*/);
        Fn(() => j, /*[lambdaset*/j++/*]lambdaset*/);
        j++;
        Func<int> g = () =>
        {
            Two(j, /*[inlambda*/N("e")/*]inlambda*/);
            return 1;
        };
        g();
    }
    static void Arrays()
    {
        string a = "a";
        Show(a, /*[parr*/N("e")/*]parr*/);
        Span(a, /*[pspan*/N("e")/*]pspan*/);
        Seq(a, /*[pseq*/N("e")/*]pseq*/);
        Lst(a, /*[plist*/N("e")/*]plist*/);
        var arr = new[] { a, /*[arrel*/N("e")/*]arrel*/, N("last") };
        var arr2 = new[] { N("first"), /*[arrel2*/N("e")/*]arrel2*/ };
        Show(arr);
        Show(arr2);
        int[] nums = { 1, /*[arrel3*/N("e").Length/*]arrel3*/ };
        int[][] jag = { new[] { 1 }, new[] { 2, /*[jag*/N("e").Length/*]jag*/ } };
        Two(nums[1], jag[1][1]);
        Two(new string('c', /*[ctor*/N("e").Length/*]ctor*/), 1);
        Two(new Tuple<string, string>(N("1"), /*[ctor2*/N("e")/*]ctor2*/), 1);
        Two(new List<int>(/*[ctorinit*/N("eee").Length/*]ctorinit*/) { 1, N("i").Length }.Capacity, 1);
        Two(new int[2, /*[size*/N("e").Length/*]size*/].Length, 1);
    }
    static void Patterns()
    {
        object o = "abc";
        Two(o is string, /*[istype*/N("e")/*]istype*/);
        Two(o is string { Length: 3 }, /*[isprop*/N("e")/*]isprop*/);
        Two(o is string q && q.Length > 1, /*[isdecl*/N("e")/*]isdecl*/);
        Two(/*[governing*/N("abc")/*]governing*/ switch { "abc" => 1, _ => 2 }, 1);
        Two(o as string, /*[asop*/N("e")/*]asop*/);
        var t = (1, 2);
        Two(t.Item1, /*[tup*/N("e")/*]tup*/);
        Two((o, 1), /*[tuple*/N("e")/*]tuple*/);
        (object, long) w = (o, /*[tupconv*/N("e").Length/*]tupconv*/);
        Two(w, 1);
        Two(o?.ToString(), /*[condacc*/N("e")/*]condacc*/);
        Two(t == (1, 2), /*[tupeq*/N("e")/*]tupeq*/);
    }
    static void Goto()
    {
        int n = 0;
        var fs = new List<Func<int>>();
        again:
        int c = n;
        fs.Add(() =>
        {
            Two(c, /*[gotocap*/N("g")/*]gotocap*/);
            return c;
        });
        n++;
        if (n < 3)
        {
            goto again;
        }
        foreach (var f in fs) f();
    }
    static IEnumerable<int> Steps(Func<int> advance, List<Action> acts)
    {
        int v = 1;
        acts.Add(() =>
        {
            Two(v, /*[itercap*/advance()/*]itercap*/);
        });
        yield return v;
        v = 2;
        yield return v;
        v = 3;
        yield return v;
    }
    static void Iter()
    {
        IEnumerator<int> e = null;
        var acts = new List<Action>();
        e = Steps(() => { e.MoveNext(); return e.Current; }, acts).GetEnumerator();
        e.MoveNext();
        acts[0]();
        acts[0]();
    }
    static void Outs()
    {
        var d = new Dictionary<string, int> { ["a"] = 4 };
        d.TryGetValue("a", out var v);
        Two(v, /*[outvar*/N("e")/*]outvar*/);
        d.TryGetValue(/*[outarg*/N("a")/*]outarg*/, out v);
        Two(d.TryGetValue("a", out v), /*[outthen*/v + 1/*]outthen*/);
        int h = 1;
        var holder = new Keep(ref h);
        Two(h, /*[kept*/holder.Set()/*]kept*/);
        var (x, y) = (1, 2);
        Two(x, /*[deconvar*/N("e")/*]deconvar*/);
    }
    ref struct Keep { ref int _r; public Keep(ref int r) { _r = ref r; } public int Set() => ++_r; }
    static void Linq()
    {
        var items = new[] { 1, 2, 3, 4 };
        IEnumerable<int> q = null;
        int lim = 1;
        {
            q = items.Where(i => i > /*[limit*/lim/*]limit*/);
        }
        lim = 3;
        Two(string.Join(",", q), 1);
    }
    static void Pair(string a, string b, string c = "d") => Two(a + b + c, 1);
    static void Named()
    {
        string a = "a";
        Pair(b: N("b"), a: /*[named*/N("e")/*]named*/);
        Pair(b: a, a: /*[named2*/N("e")/*]named2*/);
        Pair(a: /*[named3*/N("e")/*]named3*/, b: N("b"));
    }
}
