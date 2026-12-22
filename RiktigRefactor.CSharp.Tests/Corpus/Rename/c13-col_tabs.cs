// ATTACK a renamed
class P { static void Main() {		string s = "é‍"; int a = 1, b = 2; int z = a+/*@a*/b; System.Console.WriteLine(s + a + b + z); } }
