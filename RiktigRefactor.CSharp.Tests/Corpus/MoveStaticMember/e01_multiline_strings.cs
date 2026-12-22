// ATTACK 1 Deep.Er.T
// ATTACK 2 Deep.Er.T
// ATTACK 3 Deep.Er.T
// ATTACK 4 Deep.Er.T
// ATTACK 5 Flat
// ATTACK 6 Deep.Er.T
using System;
static class S {
    public static string /*@1*/Verb() => @"line1
    line2
  line3";
    public static string /*@2*/Raw() => """
        raw1
          raw2
        """;
    public static string /*@3*/Interp(int x) => $@"a{x}
    b{
        x + 1
    }
c";
    public static string /*@4*/Cmt() { /* a
      b */ return "cmt" +
            "x"; }
    public static string /*@6*/RawI(int x) => $$"""
          r{{x}}
        q
        """;
}
static class Flat { }
namespace Deep { namespace Er {
            static class T {
                        public static string /*@5*/VerbT() => @"t1
                        t2";
            }
} }
static class Program { static void Main() {
    Console.WriteLine(S.Verb().Length + S.Verb()); Console.WriteLine(S.Raw().Length + S.Raw()); Console.WriteLine(S.Interp(1).Length + S.Interp(1)); Console.WriteLine(S.Cmt()); Console.WriteLine(Deep.Er.T.VerbT().Length); Console.WriteLine(S.RawI(3).Length + S.RawI(3)); } }
