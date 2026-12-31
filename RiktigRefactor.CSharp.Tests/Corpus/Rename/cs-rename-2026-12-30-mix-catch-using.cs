// ATTACK a e2
// ATTACK b s
using System;
class P { static string s = "f"; static void Main() { try { using var /*@b*/r = new System.IO.StringReader("a"); Console.WriteLine(r.ReadLine() + s); throw new Exception("m"); } catch (Exception /*@a*/e) when (e.Message == "m") { Console.WriteLine(e.Message); } } }
