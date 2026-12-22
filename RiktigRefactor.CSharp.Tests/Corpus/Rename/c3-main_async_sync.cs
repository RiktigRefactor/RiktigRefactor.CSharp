// ATTACK a Main
// ATTACK b Run
using System.Threading.Tasks;
class A { static async Task /*@b*/Main() { await Task.Yield(); System.Console.WriteLine("A"); } }
class B { static void /*@a*/Start() { System.Console.WriteLine("B"); } }
