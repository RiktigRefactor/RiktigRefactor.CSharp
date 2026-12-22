// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 T
// ATTACK 7 T
using System;
static class S {
    public static string /*@1*/M1() => "S.M1";
    public static string /*@2*/M2() => "S.M2";
    public static string /*@3*/M3() => "S.M3";
    public static string /*@4*/M4() => "S.M4";
    public static string /*@5*/M5() => "S.M5";
    public static string /*@6*/M6() => "S.M6";
    public static string /*@7*/M7() => "S.M7";
}
static class T { }
class Fake { public string M4() => "fake4"; public string M6() => "fake6"; public string M7() => "fake7"; }
class Use1 { int T = 5; public string Go() => S.M1(); }
class Use2 { static class T { public static string M2() => "nested T"; } public string Go() => S.M2(); }
class Use3<T> { public string Go() => S.M3(); }
class Use4 { public string Go() { var T = new Fake(); return S.M4(); } }
namespace N { static class T { public static string M5() => "N.T"; } class Use5 { public string Go() => S.M5(); } }
class Use6 { Fake T => new Fake(); public string Go() => S.M6(); }
class Use7 { public string Go(Fake T) => S.M7(); }
static class Program { static void Main() {
    Console.WriteLine(new Use1().Go()); Console.WriteLine(new Use2().Go()); Console.WriteLine(new Use3<int>().Go()); Console.WriteLine(new Use4().Go());
    Console.WriteLine(new N.Use5().Go()); Console.WriteLine(new Use6().Go()); Console.WriteLine(new Use7().Go(new Fake())); } }
