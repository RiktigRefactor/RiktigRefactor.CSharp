// ATTACK a Total
using System;
class C { public string /*@a*/Count = "4"; } class P { static void Main() { C? c = new C(); var d = new { c?.Count }; Console.WriteLine(d); } }
