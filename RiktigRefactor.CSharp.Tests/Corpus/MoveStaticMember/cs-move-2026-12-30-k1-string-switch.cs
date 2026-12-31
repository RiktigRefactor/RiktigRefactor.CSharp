// ATTACK a Q
using System;
class P { public static int /*@a*/F(string s) => s switch { "a" => 1, "b" => 2, "c" => 3, "d" => 4, "e" => 5, "f" => 6, "g" => 7, "h" => 8, { Length: > 5 } => 9, _ => 0 }; static void Main() => Console.WriteLine(F("g") + F("zzzzzzz") + F("")); }
class Q { public static string Length = "x"; }
