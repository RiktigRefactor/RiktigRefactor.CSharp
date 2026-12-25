// ATTACK ovlit V
// ATTACK enlit V
// ATTACK fs V
// ATTACK dl V
// ATTACK nul V
// ATTACK mg V
// ATTACK deflt V
// ATTACK cond V
// ATTACK tup V
// ATTACK constexpr V
// ATTACK newt V
// ATTACK sw V
// ATTACK coll V
// ATTACK chr V
// ATTACK dyn V
// ATTACK nullab V
using System;
using System.Collections.Generic;
enum Col { None = 0, Red = 1 }
static class Program
{
    static void W(string s) => Console.WriteLine(s);
    static void Ov(byte b) => W("byte"); static void Ov(long l) => W("long");
    static void En(Col c) => W("Col"); static void En(object o) => W("object");
    static void Fs(FormattableString f) => W("FS " + f.Format); static void Fs(object o) => W("obj " + o);
    static void Dl(Func<long> f) => W("long"); static void Dl(Delegate d) => W("delegate " + d.GetType().Name);
    static void Nu(string? s) => W("string"); static void Nu(object? o) => W("object");
    static int Foo() => 1;
    static void Df(int x) => W("int " + x); static void Df(object? o) => W("object");
    static void Cn(long? x) => W("long? " + x); static void Cn(int x) => W("int"); static void Cn(object o) => W("object");
    static void Tp((long, object) t) => W("long " + t.Item2.GetType().Name); static void Tp(object o) => W("object " + o.GetType());
    static void Nw(List<int> l) => W("list"); 
    static void Cl(Span<int> s) => W("span"); static void Cl(IEnumerable<int> s) => W("enumerable " + s.GetType().Name);
    static void Ch(char c) => W("char"); static void Ch(int c) => W("int");
    static void Dy(object o) => W("object"); static void Dy(int o) => W("int");
    static void Nl(int? o) => W("int?"); static void Nl(object o) => W("long");
    static void Main()
    {
        int n = 3; bool b = n > 2;
        Ov(/*[ovlit*/1/*]ovlit*/);
        En(/*[enlit*/0/*]enlit*/);
        Fs(/*[fs*/$"n={n}"/*]fs*/);
        Dl(/*[dl*/() => 1/*]dl*/);
        Nu(/*[nul*/null/*]nul*/);
        Dl(/*[mg*/Foo/*]mg*/);
        Df(/*[deflt*/default/*]deflt*/);
        Cn(/*[cond*/b ? 1 : null/*]cond*/);
        Tp(/*[tup*/(1, 2)/*]tup*/);
        Ov(/*[constexpr*/1 + 2/*]constexpr*/);
        Nw(/*[newt*/new()/*]newt*/);
        Cn(/*[sw*/n switch { 3 => 1, _ => null }/*]sw*/);
        Cl(/*[coll*/[1, 2]/*]coll*/);
        Ch(/*[chr*/b ? 'a' : 'b'/*]chr*/);
        dynamic d = 1;
        Dy(/*[dyn*/d/*]dyn*/);
        Nl(/*[nullab*/n/*]nullab*/);
    }
}
