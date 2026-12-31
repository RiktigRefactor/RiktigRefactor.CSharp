// ATTACK a kind
using System;
class P { static string F(int /*@a*/k) => k switch { 1 => "one", _ => throw new ArgumentOutOfRangeException(nameof(k)) }; static void Main() { Console.WriteLine(F(1)); try { F(2); } catch (ArgumentException) { Console.WriteLine("ex"); } } }
