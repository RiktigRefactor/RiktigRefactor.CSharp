// ATTACK a nameof
class P { static void Main() { int count = 3; string /*@a*/f(object o) => "d:" + o; System.Console.WriteLine(nameof(count)); System.Console.WriteLine(f(count)); } }
