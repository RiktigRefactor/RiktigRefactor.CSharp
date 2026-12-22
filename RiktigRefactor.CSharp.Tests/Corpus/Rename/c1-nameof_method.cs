// ATTACK a nameof
class P { static string /*@a*/Describe(object o) => "desc:" + o; static void Main() { int count = 3; System.Console.WriteLine(nameof(count)); System.Console.WriteLine(Describe(count)); } }
