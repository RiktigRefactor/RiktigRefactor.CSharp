// ATTACK a cpus
// ATTACK b pid
using System.Runtime.InteropServices;
class P { static extern int /*@a*/nprocs { [DllImport("libc")] get; [DllImport("libc", EntryPoint = "getpid")] set; }
  static extern int /*@b*/Pid { [DllImport("libc", EntryPoint = "getpid")] get; }
  static void Main() { System.Console.WriteLine(nprocs > 0); System.Console.WriteLine(Pid > 0); } }
