// ATTACK a Tot
// ATTACK b Tot
using System;
using System.Runtime.CompilerServices;
class P { static string N([CallerMemberName] string s = "") => s; static string /*@a*/T = N(); static string U { get; } = N(); class Q { public string S; public Q([CallerMemberName] string s = "") => S = s; } static Q /*@b*/q = new(); static void Main() { Console.WriteLine(T + U + q.S); } }
