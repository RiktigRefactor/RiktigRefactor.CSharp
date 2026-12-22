// ATTACK a pid
// ATTACK b pid2
using System.Runtime.InteropServices;
partial class P { private static partial int /*@a*/getpid(); [DllImport("libc")] private static extern partial int getpid();
  interface I { [DllImport("libc")] static extern int /*@b*/getppid(); }
  static void Main() { System.Console.WriteLine((getpid() > 0) + " " + (I.getppid() > 0)); } }
