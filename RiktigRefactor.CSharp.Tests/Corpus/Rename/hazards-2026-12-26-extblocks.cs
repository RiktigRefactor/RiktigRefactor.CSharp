// ATTACK a Size
// ATTACK b Len
// ATTACK c self
// ATTACK d U
// ATTACK e Item1
using System; using System.Collections.Generic; using System.Linq;
static class E { extension<T>(IEnumerable<T> /*@c*/src) { public int /*@a*/Num => src.Count(); public static string /*@b*/Kind() => typeof(T).Name; } extension(string s) { public int Size => -1; public char /*@e*/First => s[0]; } }
static class E2 { extension</*@d*/K>(List<K> l) { public int Size => l.Count * 100; } }
class P { static void Main() { var l = new List<int> { 1, 2 }; Console.WriteLine(l.Num); Console.WriteLine("abc".Num); Console.WriteLine("abc".Size); Console.WriteLine(l.Size); Console.WriteLine(List<int>.Kind()); Console.WriteLine("q".First); } }
