// ATTACK anon v --all
// ATTACK withexpr v --all
// ATTACK asobject v --all
// ATTACK castiface v --all
// ATTACK castobj v --all
// ATTACK tupleobj v --all
// ATTACK arr v --all
// ATTACK withstruct v --all
// ATTACK nullableval v --all
// ATTACK substring v --all
// ATTACK strindex v --all
// ATTACK chartostr v --all
// ATTACK constconcat v --all
// ATTACK enumbox v --all
// ATTACK defaultexpr v --all
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    record R(int X) { public int Y; }
    record struct RS(int X);
    static void Reset() { }
    static void anon()
    {
        var k = 1;
        var a = /*[anon*/new { A = k }/*]anon*/;
        var b = new { A = k };
        L(ReferenceEquals(a, b));
    }
    static void withexpr()
    {
        var r = new R(1);
        var a = /*[withexpr*/r with { X = 2 }/*]withexpr*/;
        var b = r with { X = 2 };
        a.Y = 5;
        L(ReferenceEquals(a, b) + " " + b.Y);
    }
    static void asobject()
    {
        var k = 1;
        var a = /*[asobject*/k as object/*]asobject*/;
        var b = k as object;
        L(ReferenceEquals(a, b));
    }
    static void castiface()
    {
        var k = 1;
        var a = /*[castiface*/(IComparable)k/*]castiface*/;
        var b = (IComparable)k;
        L(ReferenceEquals(a, b));
    }
    static void castobj()
    {
        var k = 1;
        var a = /*[castobj*/(object)k/*]castobj*/;
        var b = (object)k;
        L(ReferenceEquals(a, b));
    }
    static void tupleobj()
    {
        var k = 1;
        object a = /*[tupleobj*/(k, 2)/*]tupleobj*/;
        object b = (k, 2);
        L(ReferenceEquals(a, b));
    }
    static void arrnew()
    {
        var k = 1;
        var a = /*[arr*/new[] { k }/*]arr*/;
        var b = new[] { k };
        a[0] = 9;
        L(b[0]);
    }
    static void withstruct()
    {
        var r = new RS(1);
        var a = /*[withstruct*/r with { X = 2 }/*]withstruct*/;
        var b = r with { X = 2 };
        L(a.X + b.X);
    }
    static void nullableval()
    {
        int? n = 3;
        var a = /*[nullableval*/n.Value + 1/*]nullableval*/;
        n = null;
        try { var b = n.Value + 1; L(b); } catch (InvalidOperationException) { L("no value " + a); }
    }
    static void substring()
    {
        var s = "abc";
        var a = /*[substring*/s[1../*]substring*/];
        var b = s[1..];
        L(ReferenceEquals(a, b));
    }
    static void strindex()
    {
        var s = "abc";
        var a = /*[strindex*/s[1/*]strindex*/];
        var b = s[1];
        L(a + "" + b);
    }
    static void chartostr()
    {
        var c = 'x';
        var a = /*[chartostr*/c + ""/*]chartostr*/;
        var b = c + "";
        L(ReferenceEquals(a, b));
    }
    static void constconcat()
    {
        const string P1 = "a";
        var a = /*[constconcat*/P1 + "b"/*]constconcat*/;
        var b = P1 + "b";
        L(ReferenceEquals(a, b));
    }
    static void enumbox()
    {
        var d = DayOfWeek.Monday;
        Enum a = /*[enumbox*/d/*]enumbox*/;
        Enum b = d;
        L(ReferenceEquals(a, b));
    }
    static void defexpr()
    {
        var a = /*[defaultexpr*/default(R)/*]defaultexpr*/;
        var b = default(R);
        L(a == b);
    }
    static void Main()
    {
        Reset(); L("== anon"); try { anon(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== withexpr"); try { withexpr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== asobject"); try { asobject(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== castiface"); try { castiface(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== castobj"); try { castobj(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== tupleobj"); try { tupleobj(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== arr"); try { arrnew(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== withstruct"); try { withstruct(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== nullableval"); try { nullableval(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== substring"); try { substring(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== strindex"); try { strindex(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== chartostr"); try { chartostr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== constconcat"); try { constconcat(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== enumbox"); try { enumbox(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== defaultexpr"); try { defexpr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
    }
}
