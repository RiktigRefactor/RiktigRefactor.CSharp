// ATTACK 1 Other.T
// ATTACK 2 Other.T
// ATTACK 3 Other.T
// ATTACK 4 Other.T
// ATTACK 5 Other.T
// ATTACK 6 Other.T
// ATTACK 7 Other.T
// ATTACK 8 Other.T
// ATTACK 9 Other.T
// ATTACK 10 Other.T
// ATTACK 11 Other.T
using System;
using Al = Home.Widget;
namespace Home {
    public class Widget { public override string ToString() => "Home.Widget"; public static string Stat() => "Home.Widget.Stat"; }
    public static class S {
        public static string Helper() => "S.Helper";
        public static int Console2 = 1;
        public class Inner { public override string ToString() => "S.Inner"; }
        public static string /*@1*/B1() => Helper();
        public static string /*@2*/B2() { Console.WriteLine("b2"); return "B2"; }
        public static string /*@3*/B3() => new Inner().ToString();
        public static string /*@4*/B4() => S.Helper();
        public static string /*@5*/B5() => nameof(Helper) + nameof(Inner);
        public static string /*@6*/B6() => new Widget().ToString();
        public static string /*@7*/B7() => new Al().ToString();
        public static string /*@8*/B8<Helper2>() => typeof(Helper2).Name + Math.Abs(-1);
        public static string /*@9*/B9() => Widget.Stat();
        public static string /*@10*/B10() => Home.Widget.Stat() + global::Home.S.Helper();
        public static string /*@11*/B11() { string s = string.Empty; return s + String.Empty + System.String.Empty + Environment.NewLine.Length; }
    }
}
namespace Other {
    public class Widget { public override string ToString() => "Other.Widget"; public static string Stat() => "Other.Widget.Stat"; }
    public static class Home { public static class Widget { public static string Stat() => "Other.Home.Widget.Stat"; } }
    public static class T {
        public static string Helper() => "T.Helper";
        public static class Console { public static void WriteLine(string s) => System.Console.WriteLine("hijacked " + s); }
        public class Inner { public override string ToString() => "T.Inner"; }
        public static int S = 3; public static int Math = 4; public static int Helper2 = 5; public static int String = 5; public static int Environment = 3; public static int System2 = 1;
    }
}
static class Program { static void Main() {
    Console.WriteLine(Home.S.B1()); Console.WriteLine(Home.S.B2()); Console.WriteLine(Home.S.B3()); Console.WriteLine(Home.S.B4()); Console.WriteLine(Home.S.B5());
    Console.WriteLine(Home.S.B6()); Console.WriteLine(Home.S.B7()); Console.WriteLine(Home.S.B8<int>()); Console.WriteLine(Home.S.B9()); Console.WriteLine(Home.S.B10()); Console.WriteLine(Home.S.B11()); } }
