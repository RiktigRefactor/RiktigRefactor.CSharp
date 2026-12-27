// ATTACK a String
// ATTACK b U
// ATTACK c Int
using System; using Int = System.Int64;
class G</*@a*/T> { public string M() => typeof(T).Name + typeof(String).Name; public string N</*@b*/V>() => typeof(V).Name; class U { } public string O</*@c*/W>() => typeof(Int).Name + typeof(W).Name; }
class P { static void Main() { var g = new G<int>(); Console.WriteLine(g.M() + g.N<long>() + g.O<byte>()); } }
