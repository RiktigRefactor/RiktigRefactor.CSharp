// ATTACK a Q
using System; using System.Threading.Tasks;
class P { static async Task Main() { Console.WriteLine("P"); await Task.Yield(); G<int>.Main(); } }
class G<T> { public static void /*@a*/Main() { Console.WriteLine("G"); } }
class Q { }
