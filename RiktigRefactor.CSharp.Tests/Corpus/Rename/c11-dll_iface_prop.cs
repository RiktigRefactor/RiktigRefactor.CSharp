// ATTACK a cpus
using System.Runtime.InteropServices;
interface I { static extern int /*@a*/nprocs { [DllImport("libc")] get; } }
class P { static void Main() { System.Console.WriteLine(I.nprocs > 0); } }
