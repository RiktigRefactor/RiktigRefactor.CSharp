// ATTACK a Q
using System;
class P { static int F(int x) => x; public static string /*@a*/F(string x) => x; static string S<T>(T f) => typeof(T).Name; static string S(Func<string, string> f) => "ss"; static void Main() { Console.WriteLine(S(F) + F(1)); } }
class Q { }
