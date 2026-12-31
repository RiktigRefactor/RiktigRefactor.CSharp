// ATTACK a AttributeUsageAttribute
// ATTACK b FlagsAttribute
using System;
[/*@a*/Usage] class X : Attribute { } class UsageAttribute : Attribute { } class /*@b*/Fl : Attribute { }
[Flags] enum E { A = 1, B = 2 }
class P { static void Main() { Console.WriteLine(((E)3).ToString().Length); } }
