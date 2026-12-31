// ATTACK a Pid
using System;
using System.Runtime.InteropServices;
class P { static extern int /*@a*/X { [DllImport("libc")] get; } static void Main() { try { Console.WriteLine(X); } catch (Exception e) { Console.WriteLine(e.Message.Contains("get_X")); } } }
