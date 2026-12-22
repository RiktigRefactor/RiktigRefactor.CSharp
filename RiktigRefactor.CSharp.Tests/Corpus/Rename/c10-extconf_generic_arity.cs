// ATTACK a Make
// ATTACK b Make
class F { public static string Make<T>() => "generic"; public static string /*@a*/Create() => "plain"; public static string /*@b*/Build<T, U>() => "two"; }
class P { static void Main() { System.Console.WriteLine(F.Make<int>() + F.Create() + F.Build<int, int>()); System.Func<string> f = F.Create; System.Console.WriteLine(f()); } }
