// ATTACK a Bb
// ATTACK b Cc
using System; using System.Collections.Generic;
class P { static int /*@a*/Aa = 1; static int /*@b*/Total(int x) { ArgumentOutOfRangeException.ThrowIfNegative(x, nameof(x)); return x; }
 static void Main() { switch ("Aa") { case nameof(Aa): Console.WriteLine("yes"); break; default: Console.WriteLine("no"); break; } try { Total(-1); } catch (Exception e) { Console.WriteLine(e.GetType()); } throw_(); }
 static void throw_() { try { throw new KeyNotFoundException(nameof(Aa)); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
