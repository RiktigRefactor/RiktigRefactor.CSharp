// ATTACK a Q
using System;
class P { static int F(int x) => x; public static string /*@a*/F(string x) => x; static string S(Func<int, int> f) => "ii"; static string S(Delegate o) => "o"; static void Main() { Console.WriteLine(S(F) + F("a") + F(1)); } }
class Q { }
