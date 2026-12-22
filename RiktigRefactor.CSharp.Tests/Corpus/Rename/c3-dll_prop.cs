// ATTACK a cpus
using System.Runtime.InteropServices;
class P { static extern int /*@a*/nprocs { [DllImport("libc")] get; }
  static void Main() { System.Console.WriteLine(nprocs > 0); } }
