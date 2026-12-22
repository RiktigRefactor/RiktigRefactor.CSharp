// ATTACK a Run
using System.Threading.Tasks;
class A { static void /*@a*/Main() { System.Console.WriteLine("A"); } }
class B { static async Task Main() { await Task.Yield(); System.Console.WriteLine("B"); } }
