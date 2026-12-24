// ATTACK opstring -
// ATTACK opstring2 -
// ATTACK opeq -
// ATTACK refeq -
// ATTACK opconv -
// ATTACK addstr -
// ATTACK charbool -
// ATTACK enumtext -
// ATTACK nulltext -
// ATTACK objadd -
// ATTACK hole -
// ATTACK holeobj -
// ATTACK holefield -
// ATTACK formattable -
// ATTACK known -
// ATTACK len -
// ATTACK empty -
// ATTACK bothfail -
// ATTACK nullablevalue -
// ATTACK indexfail -
// ATTACK castfail -
// ATTACK checkedfail -
// ATTACK purefail -
// ATTACK closure -
// ATTACK closurepure -
// ATTACK pure -
// ATTACK pureafterinc -
// ATTACK pureafterset -
// ATTACK lambda -
// ATTACK lambdaset -
// ATTACK inlambda -
// ATTACK parr -
// ATTACK pspan -
// ATTACK pseq -
// ATTACK plist -
// ATTACK arrel -
// ATTACK arrel2 -
// ATTACK arrel3 -
// ATTACK jag -
// ATTACK ctor -
// ATTACK ctor2 -
// ATTACK ctorinit -
// ATTACK size -
// ATTACK istype -
// ATTACK isprop -
// ATTACK isdecl -
// ATTACK governing -
// ATTACK asop -
// ATTACK tup -
// ATTACK tuple -
// ATTACK tupconv -
// ATTACK condacc -
// ATTACK tupeq -
// ATTACK gotocap -
// ATTACK itercap -
// ATTACK outvar -
// ATTACK outarg -
// ATTACK outthen -
// ATTACK kept -
// ATTACK deconvar -
// ATTACK limit -
// ATTACK named -
// ATTACK named2 -
// ATTACK named3 -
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
        var /*@opstring*/v_opstring = N("e");
        Two(o + "x", v_opstring);
        var /*@opstring2*/v_opstring2 = N("e");
        Two("x" + o, v_opstring2);
        var /*@opeq*/v_opeq = N("e");
        Two(o == null, v_opeq);
        var /*@refeq*/v_refeq = N("e");
        Two((object)o == null, v_refeq);
        var /*@opconv*/v_opconv = N("e");
        Two((int)o, v_opconv);
        string s = "s";
        var /*@addstr*/v_addstr = N("e");
        s += v_addstr;
        var /*@charbool*/v_charbool = N("e");
        s = s + 'c' + true + v_charbool;
        var /*@enumtext*/v_enumtext = N("e");
        s = s + Color.Red + v_enumtext;
        int? n = 4;
        var /*@nulltext*/v_nulltext = N("e");
        s = s + n + v_nulltext;
        object ob = new Obj();
        var /*@objadd*/v_objadd = ((Obj)ob).Change();
        ob += v_objadd;
        Two(s, ob);
    }
    static void Texts()
    {
        var o = new Obj();
        string a = "a";
        var /*@hole*/v_hole = N("e");
        Two($"{a}{v_hole}", 1);
        var /*@holeobj*/v_holeobj = o.Change();
        Two($"{o}{v_holeobj}", 1);
        var /*@holefield*/v_holefield = o.Change();
        Two($"{o.S}{v_holefield}", 1);
        var /*@formattable*/v_formattable = o.Change();
        FormattableString f = $"{o}{v_formattable}";
        Two(f.ToString(), 1);
        var /*@known*/v_known = N("e");
        Two(string.IsNullOrEmpty(a), v_known);
        var /*@len*/v_len = N("e");
        Two(a.Length, v_len);
        var /*@empty*/v_empty = N("e");
        Two(string.Empty, v_empty);
    }
    static decimal Max = decimal.MaxValue;
    static void FailBoth()
    {
        decimal d = Max;
        int zero = 0;
        var /*@bothfail*/v_bothfail = 1 / zero;
        Two(d + d, v_bothfail);
    }
    static void FailNullable()
    {
        int? n = null;
        var /*@nullablevalue*/v_nullablevalue = N("e");
        Two(n.Value, v_nullablevalue);
    }
    static void FailIndex()
    {
        string s = "ab";
        int zero = 0;
        var /*@indexfail*/v_indexfail = 1 % zero;
        Two(s[5], v_indexfail);
    }
    static void FailCast()
    {
        object s = "ab";
        var /*@castfail*/v_castfail = N("e");
        Two((Op)s, v_castfail);
    }
    static void FailChecked()
    {
        int m = int.MaxValue;
        checked
        {
            var /*@checkedfail*/v_checkedfail = N("e");
            Two(m + 1, v_checkedfail);
        }
    }
    static void FailPure()
    {
        string z = null;
        var /*@purefail*/v_purefail = z.Length;
        Two(N("x"), v_purefail);
    }
    static void Closures()
    {
        int i = 1, j = 1;
        Func<int> bump = () => ++i;
        var /*@closure*/v_closure = bump();
        Two(i, v_closure);
        var /*@closurepure*/v_closurepure = i * 2;
        Two(bump(), v_closurepure);
        var /*@pure*/v_pure = j * 2 + 1;
        Two(bump(), v_pure);
        var /*@pureafterinc*/v_pureafterinc = j * 2;
        Two(j++, v_pureafterinc);
        var /*@pureafterset*/v_pureafterset = j * 2;
        Two(j = 7, v_pureafterset);
        var /*@lambda*/v_lambda = N("e").Length;
        Fn(() => j, v_lambda);
        var /*@lambdaset*/v_lambdaset = j++;
        Fn(() => j, v_lambdaset);
        j++;
        Func<int> g = () =>
        {
            var /*@inlambda*/v_inlambda = N("e");
            Two(j, v_inlambda);
            return 1;
        };
        g();
    }
    static void Arrays()
    {
        string a = "a";
        var /*@parr*/v_parr = N("e");
        Show(a, v_parr);
        var /*@pspan*/v_pspan = N("e");
        Span(a, v_pspan);
        var /*@pseq*/v_pseq = N("e");
        Seq(a, v_pseq);
        var /*@plist*/v_plist = N("e");
        Lst(a, v_plist);
        var /*@arrel*/v_arrel = N("e");
        var arr = new[] { a, v_arrel, N("last") };
        var /*@arrel2*/v_arrel2 = N("e");
        var arr2 = new[] { N("first"), v_arrel2 };
        Show(arr);
        Show(arr2);
        var /*@arrel3*/v_arrel3 = N("e").Length;
        int[] nums = { 1, v_arrel3 };
        var /*@jag*/v_jag = N("e").Length;
        int[][] jag = { new[] { 1 }, new[] { 2, v_jag } };
        Two(nums[1], jag[1][1]);
        var /*@ctor*/v_ctor = N("e").Length;
        Two(new string('c', v_ctor), 1);
        var /*@ctor2*/v_ctor2 = N("e");
        Two(new Tuple<string, string>(N("1"), v_ctor2), 1);
        var /*@ctorinit*/v_ctorinit = N("eee").Length;
        Two(new List<int>(v_ctorinit) { 1, N("i").Length }.Capacity, 1);
        var /*@size*/v_size = N("e").Length;
        Two(new int[2, v_size].Length, 1);
    }
    static void Patterns()
    {
        object o = "abc";
        var /*@istype*/v_istype = N("e");
        Two(o is string, v_istype);
        var /*@isprop*/v_isprop = N("e");
        Two(o is string { Length: 3 }, v_isprop);
        var /*@isdecl*/v_isdecl = N("e");
        Two(o is string q && q.Length > 1, v_isdecl);
        var /*@governing*/v_governing = N("abc");
        Two(v_governing switch { "abc" => 1, _ => 2 }, 1);
        var /*@asop*/v_asop = N("e");
        Two(o as string, v_asop);
        var t = (1, 2);
        var /*@tup*/v_tup = N("e");
        Two(t.Item1, v_tup);
        var /*@tuple*/v_tuple = N("e");
        Two((o, 1), v_tuple);
        var /*@tupconv*/v_tupconv = N("e").Length;
        (object, long) w = (o, v_tupconv);
        Two(w, 1);
        var /*@condacc*/v_condacc = N("e");
        Two(o?.ToString(), v_condacc);
        var /*@tupeq*/v_tupeq = N("e");
        Two(t == (1, 2), v_tupeq);
    }
    static void Goto()
    {
        int n = 0;
        var fs = new List<Func<int>>();
        again:
        int c = n;
        fs.Add(() =>
        {
            var /*@gotocap*/v_gotocap = N("g");
            Two(c, v_gotocap);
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
            var /*@itercap*/v_itercap = advance();
            Two(v, v_itercap);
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
        var /*@outvar*/v_outvar = N("e");
        Two(v, v_outvar);
        var /*@outarg*/v_outarg = N("a");
        d.TryGetValue(v_outarg, out v);
        var /*@outthen*/v_outthen = v + 1;
        Two(d.TryGetValue("a", out v), v_outthen);
        int h = 1;
        var holder = new Keep(ref h);
        var /*@kept*/v_kept = holder.Set();
        Two(h, v_kept);
        var (x, y) = (1, 2);
        var /*@deconvar*/v_deconvar = N("e");
        Two(x, v_deconvar);
    }
    ref struct Keep { ref int _r; public Keep(ref int r) { _r = ref r; } public int Set() => ++_r; }
    static void Linq()
    {
        var items = new[] { 1, 2, 3, 4 };
        IEnumerable<int> q = null;
        int lim = 1;
        {
            var /*@limit*/v_limit = lim;
            q = items.Where(i => i > v_limit);
        }
        lim = 3;
        Two(string.Join(",", q), 1);
    }
    static void Pair(string a, string b, string c = "d") => Two(a + b + c, 1);
    static void Named()
    {
        string a = "a";
        var /*@named*/v_named = N("e");
        Pair(b: N("b"), a: v_named);
        var /*@named2*/v_named2 = N("e");
        Pair(b: a, a: v_named2);
        var /*@named3*/v_named3 = N("e");
        Pair(a: v_named3, b: N("b"));
    }
}
