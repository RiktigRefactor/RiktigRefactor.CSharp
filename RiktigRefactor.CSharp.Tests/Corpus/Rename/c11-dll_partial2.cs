// ATTACK a pid
// ATTACK b ppid
// ATTACK c pid3
using System.Runtime.InteropServices;
partial class P { [DllImport("libc")] private static partial int /*@a*/getpid(); private static extern partial int getpid();
  private static partial int getppid(); [DllImport("libc")] private static extern partial int /*@b*/getppid();
  static void Main() { System.Console.WriteLine((getpid() > 0) + " " + (getppid() > 0) + (Q./*@c*/getpid() > 0)); } }
partial class Q { internal static partial int getpid(); }
//// FILE Q.cs
using System.Runtime.InteropServices;
partial class Q { [DllImport("libc")] internal static extern partial int getpid(); }

