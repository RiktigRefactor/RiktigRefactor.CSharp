// ATTACK div Extracted
// ATTACK mod Extracted
// ATTACK minDiv Extracted
// ATTACK arr Extracted
// ATTACK newArr Extracted
// ATTACK cast Extracted
// ATTACK castRef Extracted
// ATTACK nre Extracted
// ATTACK nreField Extracted
// ATTACK covar Extracted
// ATTACK decAdd Extracted
// ATTACK decDiv Extracted
// ATTACK decConv Extracted
// ATTACK dblDec Extracted
// ATTACK nullVal Extracted
// ATTACK nullCast Extracted
// ATTACK delNull Extracted
// ATTACK foreachNull Extracted
// ATTACK lockNull Extracted
// ATTACK switchExpr Extracted
// ATTACK cctor Extracted
// ATTACK concat Extracted
// ATTACK interp Extracted
// ATTACK userConv Extracted
// ATTACK checkedAdd Extracted
// ATTACK checkedConv Extracted
// ATTACK strIdx Extracted
// ATTACK propPat Extracted
// ATTACK unbox Extracted
// ATTACK throwNull Extracted
// ATTACK newObj Extracted
// ATTACK eq Extracted
// ATTACK dyn Extracted
// ATTACK deconstruct Extracted
// ATTACK coll Extracted
// ATTACK toStr Extracted
// ATTACK asSpan Extracted
// ATTACK checkedNeg Extracted
// ATTACK checkedMul Extracted
// ATTACK enumParse Extracted
// ATTACK first Extracted
// ATTACK incChecked Extracted
// ATTACK uncheckedOk Extracted
// ATTACK fieldInit Extracted
// ATTACK stat Extracted
// ATTACK index Extracted
// ATTACK shift Extracted
// ATTACK fdiv Extracted
// ATTACK nullCoal Extracted
// ATTACK isType Extracted
// ATTACK asType Extracted
// ATTACK nullCond Extracted
// ATTACK boxing Extracted
// ATTACK newStruct Extracted
// ATTACK tupleMk Extracted
// ATTACK arrLen Extracted
// ATTACK longDiv Extracted
// ATTACK charConv Extracted
// ATTACK uadd Extracted
// ATTACK typeofX Extracted
// ATTACK defaultX Extracted
// ATTACK sizeofX Extracted
// ATTACK strLit Extracted
// ATTACK lambdaMk Extracted
// ATTACK arrNull Extracted
// ATTACK arrStore Extracted
using System;
class Bad { public static int V = Init(); static int Init() => throw new Exception("cctor"); }
class Bad2 { static Bad2() { throw new Exception("cctor2"); } public static void M() { } }
class BadInit { int f = int.Parse("zz"); }
class Thrower
{
    public Thrower() { }
    public Thrower(int a) { throw new Exception("ctor"); }
    public int P => throw new Exception("P");
    public override string ToString() => throw new Exception("ToString");
    public static bool operator ==(Thrower a, Thrower b) => throw new Exception("==");
    public static bool operator !=(Thrower a, Thrower b) => true;
    public override bool Equals(object? o) => false; public override int GetHashCode() => 0;
    public void Deconstruct(out int a, out int b) => throw new Exception("Deconstruct");
}
class Conv { public static implicit operator int(Conv c) => throw new Exception("conv"); }
class C { public int fld; }
class P
{
    static int zero = 0, m1 = -1, one = 1, max = int.MaxValue, min = int.MinValue;
    static int[] arr = new int[2], arr0 = new int[0]; static int[] nularr = null!;
    static object boxed = 5; static object[] objs = new string[1]; static string nul = null!, str = "ab"; static string? nuls = null;
    static C nulc = null!; static decimal dec = 1m, decZero = 0m; static double dbl = 1e300; static int? ni = null;
    static Action act = null!; static object nulo = null!; static Thrower thrower = new Thrower(); static Conv conv = new Conv(); static dynamic dyn = new object();
    static void M_div()
    {
        int x = 0, y = 0;
        try { /*[div*/x = 1; y = 10 / zero;/*]div*/ x = 2; } catch (Exception e) { Console.WriteLine("div " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("div done x=" + x + " y=" + y);
    }
    static void M_mod()
    {
        int x = 0, y = 0;
        try { /*[mod*/x = 1; y = 10 % zero;/*]mod*/ x = 2; } catch (Exception e) { Console.WriteLine("mod " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("mod done x=" + x + " y=" + y);
    }
    static void M_minDiv()
    {
        int x = 0, y = 0;
        try { /*[minDiv*/x = 1; y = int.MinValue / m1;/*]minDiv*/ x = 2; } catch (Exception e) { Console.WriteLine("minDiv " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("minDiv done x=" + x + " y=" + y);
    }
    static void M_arr()
    {
        int x = 0, y = 0;
        try { /*[arr*/x = 1; y = arr[5];/*]arr*/ x = 2; } catch (Exception e) { Console.WriteLine("arr " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("arr done x=" + x + " y=" + y);
    }
    static void M_newArr()
    {
        int x = 0, y = 0;
        try { /*[newArr*/x = 1; var q = new int[m1];/*]newArr*/ x = 2; } catch (Exception e) { Console.WriteLine("newArr " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("newArr done x=" + x + " y=" + y);
    }
    static void M_cast()
    {
        int x = 0, y = 0;
        try { /*[cast*/x = 1; y = (int)boxed;/*]cast*/ x = 2; } catch (Exception e) { Console.WriteLine("cast " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("cast done x=" + x + " y=" + y);
    }
    static void M_castRef()
    {
        int x = 0, y = 0;
        try { /*[castRef*/x = 1; var q = (string)boxed;/*]castRef*/ x = 2; } catch (Exception e) { Console.WriteLine("castRef " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("castRef done x=" + x + " y=" + y);
    }
    static void M_nre()
    {
        int x = 0, y = 0;
        try { /*[nre*/x = 1; y = nul.Length;/*]nre*/ x = 2; } catch (Exception e) { Console.WriteLine("nre " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("nre done x=" + x + " y=" + y);
    }
    static void M_nreField()
    {
        int x = 0, y = 0;
        try { /*[nreField*/x = 1; y = nulc.fld;/*]nreField*/ x = 2; } catch (Exception e) { Console.WriteLine("nreField " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("nreField done x=" + x + " y=" + y);
    }
    static void M_covar()
    {
        int x = 0, y = 0;
        try { /*[covar*/x = 1; objs[0] = boxed;/*]covar*/ x = 2; } catch (Exception e) { Console.WriteLine("covar " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("covar done x=" + x + " y=" + y);
    }
    static void M_decAdd()
    {
        int x = 0, y = 0;
        try { /*[decAdd*/x = 1; var q = decimal.MaxValue + dec;/*]decAdd*/ x = 2; } catch (Exception e) { Console.WriteLine("decAdd " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("decAdd done x=" + x + " y=" + y);
    }
    static void M_decDiv()
    {
        int x = 0, y = 0;
        try { /*[decDiv*/x = 1; var q = dec / decZero;/*]decDiv*/ x = 2; } catch (Exception e) { Console.WriteLine("decDiv " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("decDiv done x=" + x + " y=" + y);
    }
    static void M_decConv()
    {
        int x = 0, y = 0;
        try { /*[decConv*/x = 1; y = (int)(dec * 1e20m);/*]decConv*/ x = 2; } catch (Exception e) { Console.WriteLine("decConv " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("decConv done x=" + x + " y=" + y);
    }
    static void M_dblDec()
    {
        int x = 0, y = 0;
        try { /*[dblDec*/x = 1; var q = (decimal)dbl;/*]dblDec*/ x = 2; } catch (Exception e) { Console.WriteLine("dblDec " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("dblDec done x=" + x + " y=" + y);
    }
    static void M_nullVal()
    {
        int x = 0, y = 0;
        try { /*[nullVal*/x = 1; y = ni.Value;/*]nullVal*/ x = 2; } catch (Exception e) { Console.WriteLine("nullVal " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("nullVal done x=" + x + " y=" + y);
    }
    static void M_nullCast()
    {
        int x = 0, y = 0;
        try { /*[nullCast*/x = 1; y = (int)ni;/*]nullCast*/ x = 2; } catch (Exception e) { Console.WriteLine("nullCast " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("nullCast done x=" + x + " y=" + y);
    }
    static void M_delNull()
    {
        int x = 0, y = 0;
        try { /*[delNull*/x = 1; act();/*]delNull*/ x = 2; } catch (Exception e) { Console.WriteLine("delNull " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("delNull done x=" + x + " y=" + y);
    }
    static void M_foreachNull()
    {
        int x = 0, y = 0;
        try { /*[foreachNull*/x = 1; foreach (var q in nularr) y++;/*]foreachNull*/ x = 2; } catch (Exception e) { Console.WriteLine("foreachNull " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("foreachNull done x=" + x + " y=" + y);
    }
    static void M_lockNull()
    {
        int x = 0, y = 0;
        try { /*[lockNull*/x = 1; lock (nulo) { }/*]lockNull*/ x = 2; } catch (Exception e) { Console.WriteLine("lockNull " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("lockNull done x=" + x + " y=" + y);
    }
    static void M_switchExpr()
    {
        int x = 0, y = 0;
        try { /*[switchExpr*/x = 1; y = zero switch { 1 => 1 };/*]switchExpr*/ x = 2; } catch (Exception e) { Console.WriteLine("switchExpr " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("switchExpr done x=" + x + " y=" + y);
    }
    static void M_cctor()
    {
        int x = 0, y = 0;
        try { /*[cctor*/x = 1; y = Bad.V;/*]cctor*/ x = 2; } catch (Exception e) { Console.WriteLine("cctor " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("cctor done x=" + x + " y=" + y);
    }
    static void M_concat()
    {
        int x = 0, y = 0;
        try { /*[concat*/x = 1; var q = "a" + thrower;/*]concat*/ x = 2; } catch (Exception e) { Console.WriteLine("concat " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("concat done x=" + x + " y=" + y);
    }
    static void M_interp()
    {
        int x = 0, y = 0;
        try { /*[interp*/x = 1; var q = $"{thrower}";/*]interp*/ x = 2; } catch (Exception e) { Console.WriteLine("interp " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("interp done x=" + x + " y=" + y);
    }
    static void M_userConv()
    {
        int x = 0, y = 0;
        try { /*[userConv*/x = 1; int q = conv;/*]userConv*/ x = 2; } catch (Exception e) { Console.WriteLine("userConv " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("userConv done x=" + x + " y=" + y);
    }
    static void M_checkedAdd()
    {
        int x = 0, y = 0;
        try { /*[checkedAdd*/x = 1; y = checked(max + one);/*]checkedAdd*/ x = 2; } catch (Exception e) { Console.WriteLine("checkedAdd " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("checkedAdd done x=" + x + " y=" + y);
    }
    static void M_checkedConv()
    {
        int x = 0, y = 0;
        try { /*[checkedConv*/x = 1; var q = checked((byte)max);/*]checkedConv*/ x = 2; } catch (Exception e) { Console.WriteLine("checkedConv " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("checkedConv done x=" + x + " y=" + y);
    }
    static void M_strIdx()
    {
        int x = 0, y = 0;
        try { /*[strIdx*/x = 1; var q = str[5];/*]strIdx*/ x = 2; } catch (Exception e) { Console.WriteLine("strIdx " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("strIdx done x=" + x + " y=" + y);
    }
    static void M_propPat()
    {
        int x = 0, y = 0;
        try { /*[propPat*/x = 1; var q = thrower is { P: 1 };/*]propPat*/ x = 2; } catch (Exception e) { Console.WriteLine("propPat " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("propPat done x=" + x + " y=" + y);
    }
    static void M_unbox()
    {
        int x = 0, y = 0;
        try { /*[unbox*/x = 1; var q = (long)boxed;/*]unbox*/ x = 2; } catch (Exception e) { Console.WriteLine("unbox " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("unbox done x=" + x + " y=" + y);
    }
    static void M_throwNull()
    {
        int x = 0, y = 0;
        try { /*[throwNull*/x = 1; if (zero == 0) throw null!;/*]throwNull*/ x = 2; } catch (Exception e) { Console.WriteLine("throwNull " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("throwNull done x=" + x + " y=" + y);
    }
    static void M_newObj()
    {
        int x = 0, y = 0;
        try { /*[newObj*/x = 1; var q = new Thrower(1);/*]newObj*/ x = 2; } catch (Exception e) { Console.WriteLine("newObj " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("newObj done x=" + x + " y=" + y);
    }
    static void M_eq()
    {
        int x = 0, y = 0;
        try { /*[eq*/x = 1; var q = thrower == thrower;/*]eq*/ x = 2; } catch (Exception e) { Console.WriteLine("eq " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("eq done x=" + x + " y=" + y);
    }
    static void M_dyn()
    {
        int x = 0, y = 0;
        try { /*[dyn*/x = 1; var q = dyn.Missing;/*]dyn*/ x = 2; } catch (Exception e) { Console.WriteLine("dyn " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("dyn done x=" + x + " y=" + y);
    }
    static void M_deconstruct()
    {
        int x = 0, y = 0;
        try { /*[deconstruct*/x = 1; var (q1, q2) = thrower;/*]deconstruct*/ x = 2; } catch (Exception e) { Console.WriteLine("deconstruct " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("deconstruct done x=" + x + " y=" + y);
    }
    static void M_coll()
    {
        int x = 0, y = 0;
        try { /*[coll*/x = 1; int[] q = [.. nularr];/*]coll*/ x = 2; } catch (Exception e) { Console.WriteLine("coll " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("coll done x=" + x + " y=" + y);
    }
    static void M_toStr()
    {
        int x = 0, y = 0;
        try { /*[toStr*/x = 1; var q = nulo.ToString();/*]toStr*/ x = 2; } catch (Exception e) { Console.WriteLine("toStr " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("toStr done x=" + x + " y=" + y);
    }
    static void M_asSpan()
    {
        int x = 0, y = 0;
        try { /*[asSpan*/x = 1; var q = arr[3..9];/*]asSpan*/ x = 2; } catch (Exception e) { Console.WriteLine("asSpan " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("asSpan done x=" + x + " y=" + y);
    }
    static void M_checkedNeg()
    {
        int x = 0, y = 0;
        try { /*[checkedNeg*/x = 1; y = checked(-min);/*]checkedNeg*/ x = 2; } catch (Exception e) { Console.WriteLine("checkedNeg " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("checkedNeg done x=" + x + " y=" + y);
    }
    static void M_checkedMul()
    {
        int x = 0, y = 0;
        try { /*[checkedMul*/x = 1; y = checked(max * 2);/*]checkedMul*/ x = 2; } catch (Exception e) { Console.WriteLine("checkedMul " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("checkedMul done x=" + x + " y=" + y);
    }
    static void M_enumParse()
    {
        int x = 0, y = 0;
        try { /*[enumParse*/x = 1; var q = Enum.Parse<DayOfWeek>("zz");/*]enumParse*/ x = 2; } catch (Exception e) { Console.WriteLine("enumParse " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("enumParse done x=" + x + " y=" + y);
    }
    static void M_first()
    {
        int x = 0, y = 0;
        try { /*[first*/x = 1; y = System.Linq.Enumerable.First(arr0);/*]first*/ x = 2; } catch (Exception e) { Console.WriteLine("first " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("first done x=" + x + " y=" + y);
    }
    static void M_incChecked()
    {
        int x = 0, y = 0;
        try { /*[incChecked*/x = 1; checked { max++; }/*]incChecked*/ x = 2; } catch (Exception e) { Console.WriteLine("incChecked " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("incChecked done x=" + x + " y=" + y);
    }
    static void M_uncheckedOk()
    {
        int x = 0, y = 0;
        try { /*[uncheckedOk*/x = 1; y = max + one;/*]uncheckedOk*/ x = 2; } catch (Exception e) { Console.WriteLine("uncheckedOk " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("uncheckedOk done x=" + x + " y=" + y);
    }
    static void M_fieldInit()
    {
        int x = 0, y = 0;
        try { /*[fieldInit*/x = 1; var q = new BadInit();/*]fieldInit*/ x = 2; } catch (Exception e) { Console.WriteLine("fieldInit " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("fieldInit done x=" + x + " y=" + y);
    }
    static void M_stat()
    {
        int x = 0, y = 0;
        try { /*[stat*/x = 1; Bad2.M();/*]stat*/ x = 2; } catch (Exception e) { Console.WriteLine("stat " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("stat done x=" + x + " y=" + y);
    }
    static void M_index()
    {
        int x = 0, y = 0;
        try { /*[index*/x = 1; y = arr[^9];/*]index*/ x = 2; } catch (Exception e) { Console.WriteLine("index " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("index done x=" + x + " y=" + y);
    }
    static void M_shift()
    {
        int x = 0, y = 0;
        try { /*[shift*/x = 1; y = one << 40;/*]shift*/ x = 2; } catch (Exception e) { Console.WriteLine("shift " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("shift done x=" + x + " y=" + y);
    }
    static void M_fdiv()
    {
        int x = 0, y = 0;
        try { /*[fdiv*/x = 1; var q = dbl / 0;/*]fdiv*/ x = 2; } catch (Exception e) { Console.WriteLine("fdiv " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("fdiv done x=" + x + " y=" + y);
    }
    static void M_nullCoal()
    {
        int x = 0, y = 0;
        try { /*[nullCoal*/x = 1; var q = nuls ?? "x";/*]nullCoal*/ x = 2; } catch (Exception e) { Console.WriteLine("nullCoal " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("nullCoal done x=" + x + " y=" + y);
    }
    static void M_isType()
    {
        int x = 0, y = 0;
        try { /*[isType*/x = 1; var q = boxed is string;/*]isType*/ x = 2; } catch (Exception e) { Console.WriteLine("isType " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("isType done x=" + x + " y=" + y);
    }
    static void M_asType()
    {
        int x = 0, y = 0;
        try { /*[asType*/x = 1; var q = boxed as string;/*]asType*/ x = 2; } catch (Exception e) { Console.WriteLine("asType " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("asType done x=" + x + " y=" + y);
    }
    static void M_nullCond()
    {
        int x = 0, y = 0;
        try { /*[nullCond*/x = 1; var q = nuls?.Length;/*]nullCond*/ x = 2; } catch (Exception e) { Console.WriteLine("nullCond " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("nullCond done x=" + x + " y=" + y);
    }
    static void M_boxing()
    {
        int x = 0, y = 0;
        try { /*[boxing*/x = 1; object q = y;/*]boxing*/ x = 2; } catch (Exception e) { Console.WriteLine("boxing " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("boxing done x=" + x + " y=" + y);
    }
    static void M_newStruct()
    {
        int x = 0, y = 0;
        try { /*[newStruct*/x = 1; var q = new DateTime(0);/*]newStruct*/ x = 2; } catch (Exception e) { Console.WriteLine("newStruct " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("newStruct done x=" + x + " y=" + y);
    }
    static void M_tupleMk()
    {
        int x = 0, y = 0;
        try { /*[tupleMk*/x = 1; var q = (y, x);/*]tupleMk*/ x = 2; } catch (Exception e) { Console.WriteLine("tupleMk " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("tupleMk done x=" + x + " y=" + y);
    }
    static void M_arrLen()
    {
        int x = 0, y = 0;
        try { /*[arrLen*/x = 1; y = arr.Length;/*]arrLen*/ x = 2; } catch (Exception e) { Console.WriteLine("arrLen " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("arrLen done x=" + x + " y=" + y);
    }
    static void M_longDiv()
    {
        int x = 0, y = 0;
        try { /*[longDiv*/x = 1; var q = 5L / (long)zero;/*]longDiv*/ x = 2; } catch (Exception e) { Console.WriteLine("longDiv " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("longDiv done x=" + x + " y=" + y);
    }
    static void M_charConv()
    {
        int x = 0, y = 0;
        try { /*[charConv*/x = 1; var q = (char)max;/*]charConv*/ x = 2; } catch (Exception e) { Console.WriteLine("charConv " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("charConv done x=" + x + " y=" + y);
    }
    static void M_uadd()
    {
        int x = 0, y = 0;
        try { /*[uadd*/x = 1; var q = (uint)max + 1u;/*]uadd*/ x = 2; } catch (Exception e) { Console.WriteLine("uadd " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("uadd done x=" + x + " y=" + y);
    }
    static void M_typeofX()
    {
        int x = 0, y = 0;
        try { /*[typeofX*/x = 1; var q = typeof(Bad);/*]typeofX*/ x = 2; } catch (Exception e) { Console.WriteLine("typeofX " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("typeofX done x=" + x + " y=" + y);
    }
    static void M_defaultX()
    {
        int x = 0, y = 0;
        try { /*[defaultX*/x = 1; var q = default(DateTime);/*]defaultX*/ x = 2; } catch (Exception e) { Console.WriteLine("defaultX " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("defaultX done x=" + x + " y=" + y);
    }
    static void M_sizeofX()
    {
        int x = 0, y = 0;
        try { /*[sizeofX*/x = 1; y = sizeof(int);/*]sizeofX*/ x = 2; } catch (Exception e) { Console.WriteLine("sizeofX " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("sizeofX done x=" + x + " y=" + y);
    }
    static void M_strLit()
    {
        int x = 0, y = 0;
        try { /*[strLit*/x = 1; var q = "lit";/*]strLit*/ x = 2; } catch (Exception e) { Console.WriteLine("strLit " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("strLit done x=" + x + " y=" + y);
    }
    static void M_lambdaMk()
    {
        int x = 0, y = 0;
        try { /*[lambdaMk*/x = 1; Func<int, int> q = v => v;/*]lambdaMk*/ x = 2; } catch (Exception e) { Console.WriteLine("lambdaMk " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("lambdaMk done x=" + x + " y=" + y);
    }
    static void M_arrNull()
    {
        int x = 0, y = 0;
        try { /*[arrNull*/x = 1; y = nularr[0];/*]arrNull*/ x = 2; } catch (Exception e) { Console.WriteLine("arrNull " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("arrNull done x=" + x + " y=" + y);
    }
    static void M_arrStore()
    {
        int x = 0, y = 0;
        try { /*[arrStore*/x = 1; arr[7] = 1;/*]arrStore*/ x = 2; } catch (Exception e) { Console.WriteLine("arrStore " + e.GetType().Name + " x=" + x); }
        Console.WriteLine("arrStore done x=" + x + " y=" + y);
    }
    static void Main()
    {
        M_div();
        M_mod();
        M_minDiv();
        M_arr();
        M_newArr();
        M_cast();
        M_castRef();
        M_nre();
        M_nreField();
        M_covar();
        M_decAdd();
        M_decDiv();
        M_decConv();
        M_dblDec();
        M_nullVal();
        M_nullCast();
        M_delNull();
        M_foreachNull();
        M_lockNull();
        M_switchExpr();
        M_cctor();
        M_concat();
        M_interp();
        M_userConv();
        M_checkedAdd();
        M_checkedConv();
        M_strIdx();
        M_propPat();
        M_unbox();
        M_throwNull();
        M_newObj();
        M_eq();
        M_dyn();
        M_deconstruct();
        M_coll();
        M_toStr();
        M_asSpan();
        M_checkedNeg();
        M_checkedMul();
        M_enumParse();
        M_first();
        M_incChecked();
        M_uncheckedOk();
        M_fieldInit();
        M_stat();
        M_index();
        M_shift();
        M_fdiv();
        M_nullCoal();
        M_isType();
        M_asType();
        M_nullCond();
        M_boxing();
        M_newStruct();
        M_tupleMk();
        M_arrLen();
        M_longDiv();
        M_charConv();
        M_uadd();
        M_typeofX();
        M_defaultX();
        M_sizeofX();
        M_strLit();
        M_lambdaMk();
        M_arrNull();
        M_arrStore();
    }
}
