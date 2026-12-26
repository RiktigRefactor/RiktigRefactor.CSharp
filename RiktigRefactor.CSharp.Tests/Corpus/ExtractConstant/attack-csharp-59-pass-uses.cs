// ATTACK elem Fresh
// ATTACK len Fresh
// ATTACK range Fresh
// ATTACK fullrange Fresh
// ATTACK emptyrange Fresh
// ATTACK hat Fresh
// ATTACK contains Fresh
// ATTACK containscmp Fresh
// ATTACK indexof Fresh
// ATTACK indexof3 Fresh
// ATTACK assignelem Fresh
// ATTACK increlem Fresh
// ATTACK refelem Fresh
// ATTACK inarg Fresh
// ATTACK inargkw Fresh
// ATTACK paramsarg Fresh
// ATTACK keep Fresh
// ATTACK ret Fresh
// ATTACK foreachuse Fresh
// ATTACK asspan Fresh
// ATTACK linq Fresh
// ATTACK first Fresh
// ATTACK setarg Fresh
// ATTACK condaccess Fresh
// ATTACK pattern Fresh
// ATTACK lockuse Fresh
// ATTACK equalsuse Fresh
// ATTACK hash Fresh
// ATTACK tostr Fresh
// ATTACK longlen Fresh
// ATTACK rank Fresh
// ATTACK castobj Fresh
// ATTACK dictget Fresh
// ATTACK dictadd Fresh
// ATTACK dictset Fresh
// ATTACK dictincr Fresh
// ATTACK dictdecon Fresh
// ATTACK dictkeys Fresh
// ATTACK dictcount Fresh
// ATTACK dictdefault Fresh
// ATTACK dictdup Fresh
// ATTACK dictdupidx Fresh
// ATTACK dictcmp Fresh
// ATTACK dictmissing Fresh
// ATTACK setcontains Fresh
// ATTACK setcount Fresh
// ATTACK setadd Fresh
// ATTACK setdup Fresh
// ATTACK listuse Fresh
// ATTACK objarr Fresh
// ATTACK nullelem Fresh
// ATTACK nullable Fresh
// ATTACK decimals Fresh
// ATTACK emptyarr Fresh
// ATTACK sized Fresh
// ATTACK twodim Fresh
// ATTACK jagged Fresh
// ATTACK collexpr Fresh
// ATTACK stack Fresh
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    enum E { A, B, C }
    static void Reset() { }
    static int In(in int v) => v;
    static int Sum(params int[] xs) => xs.Sum();
    static int[] Keep(int[] xs) => xs;
    static void elem()
    {
        for (var i = 0; i < 2; i++) L(/*[elem*/new[] { 10, 20, 30 }/*]elem*/[i]);
    }
    static void len()
    {
        L(/*[len*/new[] { "a", "b" }/*]len*/.Length);
    }
    static void range()
    {
        var r = /*[range*/new[] { 1, 2, 3 }/*]range*/[1..];
        r[0] = 99;
        var s = new[] { 1, 2, 3 }[1..];
        L(r[0] + " " + s[0]);
    }
    static void fullrange()
    {
        for (var i = 0; i < 2; i++)
        {
            var r = /*[fullrange*/new[] { 1, 2, 3 }/*]fullrange*/[..];
            L(r[0]);
            r[0] = 99;
        }
    }
    static void emptyrange()
    {
        for (var i = 0; i < 2; i++)
        {
            var r = /*[emptyrange*/new[] { 1, 2, 3 }/*]emptyrange*/[3..];
            L(r.Length);
        }
    }
    static void hat()
    {
        L(/*[hat*/new[] { 1, 2, 3 }/*]hat*/[^1]);
    }
    static void contains()
    {
        L(/*[contains*/new[] { 1, 2, 3 }/*]contains*/.Contains(2));
    }
    static void containscmp()
    {
        L(/*[containscmp*/new[] { "a", "B" }/*]containscmp*/.Contains("b", StringComparer.OrdinalIgnoreCase));
    }
    static void indexof()
    {
        L(Array.IndexOf(/*[indexof*/new[] { E.A, E.C }/*]indexof*/, E.C));
    }
    static void indexof3()
    {
        L(Array.IndexOf(/*[indexof3*/new[] { 1, 2, 3, 2 }/*]indexof3*/, 2, 2));
    }
    static void assignelem()
    {
        /*[assignelem*/new[] { 1, 2, 3 }/*]assignelem*/[0] = 5;
        L("assigned");
    }
    static void increlem()
    {
        var v = /*[increlem*/new[] { 1, 2, 3 }/*]increlem*/[0]++;
        L(v + " " + new[] { 1, 2, 3 }[0]);
    }
    static void refelem()
    {
        ref int r = ref /*[refelem*/new[] { 1, 2, 3 }/*]refelem*/[0];
        r = 9;
        L(r);
    }
    static void inarg()
    {
        L(In(/*[inarg*/new[] { 1, 2, 3 }/*]inarg*/[0]));
    }
    static void inargkw()
    {
        L(In(in /*[inargkw*/new[] { 1, 2, 3 }/*]inargkw*/[0]));
    }
    static void paramsarg()
    {
        L(Sum(/*[paramsarg*/new[] { 1, 2, 3 }/*]paramsarg*/));
    }
    static void keep()
    {
        L(Keep(/*[keep*/new[] { 1, 2, 3 }/*]keep*/).Length);
    }
    static void ret()
    {
        int[] Get() => /*[ret*/new[] { 1, 2, 3 }/*]ret*/;
        L(Get() == Get());
    }
    static void foreachuse()
    {
        foreach (var x in /*[foreachuse*/new[] { 1, 2 }/*]foreachuse*/) L(x);
    }
    static void asspan()
    {
        L(/*[asspan*/new[] { 1, 2 }/*]asspan*/.AsSpan().Length);
    }
    static void linq()
    {
        L(/*[linq*/new[] { 1, 2 }/*]linq*/.Select(x => x * 2).Sum());
    }
    static void first()
    {
        L(/*[first*/new[] { 1, 2 }/*]first*/.First());
    }
    static void setarg()
    {
        L(H.arrays.Contains(/*[setarg*/new[] { 1, 2 }/*]setarg*/) + " " + H.seen.Count + " " + (H.seen.Count > 1 && ReferenceEquals(H.seen[0], H.seen[^1])));
        L(H.arrays.Contains(new[] { 1, 2 }) + " " + H.seen.Count);
    }
    static void condaccess()
    {
        L(/*[condaccess*/new[] { 1, 2 }/*]condaccess*/?.Length);
    }
    static void pattern()
    {
        L(/*[pattern*/new[] { 1, 2 }/*]pattern*/ is [1, ..]);
    }
    static void lockuse()
    {
        lock (/*[lockuse*/new[] { 1 }/*]lockuse*/) { L("locked"); }
    }
    static void equalsuse()
    {
        L(/*[equalsuse*/new[] { 1 }/*]equalsuse*/.Equals(null));
    }
    static void hash()
    {
        L(/*[hash*/new[] { 1 }/*]hash*/.GetHashCode() == new[] { 1 }.GetHashCode());
    }
    static void tostr()
    {
        L(/*[tostr*/new[] { 1 }/*]tostr*/.ToString());
    }
    static void longlen()
    {
        L(/*[longlen*/new[] { 1 }/*]longlen*/.LongLength);
    }
    static void rank()
    {
        L(/*[rank*/new[] { 1 }/*]rank*/.Rank);
    }
    static void castobj()
    {
        L(((object)/*[castobj*/new[] { 1 }/*]castobj*/) is int[]);
    }
    static void dictget()
    {
        L(/*[dictget*/new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 }/*]dictget*/["b"]);
    }
    static void dictadd()
    {
        L(/*[dictadd*/new Dictionary<string, int> { { "a", 1 }, { "b", 2 } }/*]dictadd*/.TryGetValue("c", out var v) + " " + v);
    }
    static void dictset()
    {
        /*[dictset*/new Dictionary<string, int> { ["a"] = 1 }/*]dictset*/["a"] = 5;
        L("set");
    }
    static void dictincr()
    {
        var d = /*[dictincr*/new Dictionary<string, int> { ["a"] = 1 }/*]dictincr*/["a"]++;
        L(d + " " + new Dictionary<string, int> { ["a"] = 1 }["a"]);
    }
    static void dictdecon()
    {
        int other;
        (/*[dictdecon*/new Dictionary<string, int> { ["a"] = 1 }/*]dictdecon*/["a"], other) = (5, 6);
        L(other);
    }
    static void dictkeys()
    {
        L(/*[dictkeys*/new Dictionary<string, int> { ["a"] = 1 }/*]dictkeys*/.Keys.Count);
    }
    static void dictcount()
    {
        L(/*[dictcount*/new Dictionary<int, string> { { 1, "a" }, { 2, "b" } }/*]dictcount*/.Count);
    }
    static void dictdefault()
    {
        L(/*[dictdefault*/new Dictionary<int, string> { { 1, "a" } }/*]dictdefault*/.GetValueOrDefault(5, "none"));
    }
    static void dictdup()
    {
        try { L(/*[dictdup*/new Dictionary<int, string> { { 1, "a" }, { 1, "b" } }/*]dictdup*/.Count); } catch (ArgumentException) { L("dup"); }
    }
    static void dictdupidx()
    {
        L(/*[dictdupidx*/new Dictionary<int, string> { [1] = "a", [1] = "b" }/*]dictdupidx*/[1]);
    }
    static void dictcmp()
    {
        L(/*[dictcmp*/new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { ["a"] = 1 }/*]dictcmp*/.ContainsKey("A"));
    }
    static void dictmissing()
    {
        try { L(/*[dictmissing*/new Dictionary<int, string> { { 1, "a" } }/*]dictmissing*/[7]); } catch (KeyNotFoundException) { L("missing"); }
    }
    static void setcontains()
    {
        L(/*[setcontains*/new HashSet<string> { "a", "b" }/*]setcontains*/.Contains("b"));
    }
    static void setcount()
    {
        L(/*[setcount*/new HashSet<E> { E.A, E.B }/*]setcount*/.Count);
    }
    static void setadd()
    {
        L(/*[setadd*/new HashSet<int> { 1 }/*]setadd*/.Add(2));
    }
    static void setdup()
    {
        L(/*[setdup*/new HashSet<int> { 1, 1 }/*]setdup*/.Count);
    }
    static void listuse()
    {
        L(/*[listuse*/new List<int> { 1, 2 }/*]listuse*/.Count);
    }
    static void objarr()
    {
        L(/*[objarr*/new object[] { 1, "a" }/*]objarr*/.Length);
    }
    static void nullelem()
    {
        L(/*[nullelem*/new[] { "a", null }/*]nullelem*/.Length);
    }
    static void nullable()
    {
        L(/*[nullable*/new int?[] { 1, 2 }/*]nullable*/[0]);
    }
    static void decimals()
    {
        L(/*[decimals*/new[] { 1.5m, 2.5m }/*]decimals*/[1]);
    }
    static void emptyarr()
    {
        L(/*[emptyarr*/new int[] { }/*]emptyarr*/.Length);
    }
    static void sized()
    {
        L(/*[sized*/new int[2] { 1, 2 }/*]sized*/[1]);
    }
    static void twodim()
    {
        L(/*[twodim*/new[,] { { 1, 2 }, { 3, 4 } }/*]twodim*/[1, 1]);
    }
    static void jagged()
    {
        L(/*[jagged*/new[] { new[] { 1 }, new[] { 2 } }/*]jagged*/[1][0]);
    }
    static void collexpr()
    {
        int[] a = /*[collexpr*/[1, 2, 3/*]collexpr*/];
        L(a.Length);
    }
    static void stack()
    {
        Span<int> sp = /*[stack*/stackalloc[] { 1, 2 }/*]stack*/;
        L(sp.Length);
    }
    static void Main()
    {
        Reset(); L("== elem"); try { elem(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== len"); try { len(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== range"); try { range(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== fullrange"); try { fullrange(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== emptyrange"); try { emptyrange(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== hat"); try { hat(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== contains"); try { contains(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== containscmp"); try { containscmp(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== indexof"); try { indexof(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== indexof3"); try { indexof3(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== assignelem"); try { assignelem(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== increlem"); try { increlem(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== refelem"); try { refelem(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== inarg"); try { inarg(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== inargkw"); try { inargkw(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== paramsarg"); try { paramsarg(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== keep"); try { keep(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== ret"); try { ret(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== foreachuse"); try { foreachuse(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== asspan"); try { asspan(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== linq"); try { linq(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== first"); try { first(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== setarg"); try { setarg(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== condaccess"); try { condaccess(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== pattern"); try { pattern(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== lockuse"); try { lockuse(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== equalsuse"); try { equalsuse(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== hash"); try { hash(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== tostr"); try { tostr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== longlen"); try { longlen(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== rank"); try { rank(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== castobj"); try { castobj(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictget"); try { dictget(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictadd"); try { dictadd(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictset"); try { dictset(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictincr"); try { dictincr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictdecon"); try { dictdecon(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictkeys"); try { dictkeys(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictcount"); try { dictcount(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictdefault"); try { dictdefault(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictdup"); try { dictdup(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictdupidx"); try { dictdupidx(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictcmp"); try { dictcmp(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dictmissing"); try { dictmissing(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== setcontains"); try { setcontains(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== setcount"); try { setcount(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== setadd"); try { setadd(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== setdup"); try { setdup(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== listuse"); try { listuse(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== objarr"); try { objarr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== nullelem"); try { nullelem(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== nullable"); try { nullable(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== decimals"); try { decimals(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== emptyarr"); try { emptyarr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== sized"); try { sized(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== twodim"); try { twodim(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== jagged"); try { jagged(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== collexpr"); try { collexpr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== stack"); try { stack(); } catch (Exception e) { L("threw " + e.GetType().Name); }
    }
}
class Structural : IEqualityComparer<int[]> { public bool Equals(int[]? a, int[]? b) => a!.SequenceEqual(b!); public int GetHashCode(int[] a) { H.seen.Add(a); return a.Length; } }
static class H { public static HashSet<int[]> arrays = new(new Structural()); public static List<int[]> seen = new(); }
