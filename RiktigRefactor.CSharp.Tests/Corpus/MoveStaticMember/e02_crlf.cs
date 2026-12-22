// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 S
// ATTACK 1_2 U
// ATTACK 2_2 U
// ATTACK 3_2 U
//// FILE A.cs
using System;
static class S {
    public static string /*@1_2*//*@1*/Verb() => @"line1
line2";
    public static string /*@2_2*//*@2*/One() => "one";
    public static string Stay() => @"s1
s2";
}
static class Program { static void Main() {
    Console.WriteLine(S.Verb().Length); Console.WriteLine(S.One()); Console.WriteLine(S.Stay().Length); Console.WriteLine(T.Keep().Length); Console.WriteLine(U.Keep().Length); } }
//// FILE B.cs
static class T {
    public static string /*@3_2*//*@3*/Keep() => @"k1
k2";
}
//// FILE C.cs
static class U {
    public static string Keep() => @"k1
k2
k3k4";
}
