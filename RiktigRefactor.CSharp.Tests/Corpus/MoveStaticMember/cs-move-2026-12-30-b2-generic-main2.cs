// ATTACK a Q
using System; using System.Threading.Tasks;
class P { static async Task Main() { Console.WriteLine("P"); await Task.Yield(); O<int>.G.Main(null!); } }
class O<T> { public class G { public static int /*@a*/Main(string[] a) { Console.WriteLine("G"); return 0; } } }
class Q { }
