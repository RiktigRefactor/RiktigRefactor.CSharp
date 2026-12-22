// ATTACK a M
interface I { static virtual string M() => "I.M"; }
class D : I { public static string /*@a*/N() => "D.N"; }
class P { static string Call<T>() where T : I => T.M(); static void Main() { System.Console.WriteLine(Call<D>() + D.N()); } }
