// ATTACK a N.Q
// ATTACK b N.Q
using System; using L = System.Collections.Generic.List<int>; using PP = P; using Tup = (int A, int B);
class P { internal static int Z = 4; public static L /*@a*/F() => new L { PP.Z }; public static Tup /*@b*/G() => (1, Z); static void Main() { Console.WriteLine(F()[0] + PP.F().Count + G().B + PP.G().A); } }
//// FILE Q.cs
using L = System.String; using PP = System.Int32;
namespace N { class Q { static L s = ""; static PP p; static int U() => s.Length + p; } }
