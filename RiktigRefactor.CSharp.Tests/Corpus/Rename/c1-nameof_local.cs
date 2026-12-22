// ATTACK a nameof
class P { static void Main() { int count = 3; System.Func<object,string> /*@a*/f = o => "d:" + o; System.Console.WriteLine(nameof(count)); System.Console.WriteLine(f(count)); } }
