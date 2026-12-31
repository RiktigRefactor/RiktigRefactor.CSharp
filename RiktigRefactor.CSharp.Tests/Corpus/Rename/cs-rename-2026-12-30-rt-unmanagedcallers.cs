// ATTACK a Q
using System;
using System.Runtime.InteropServices;
unsafe class P { [UnmanagedCallersOnly] static int /*@a*/F(int i) => i + 1; static void Main() { delegate* unmanaged<int, int> f = &F; Console.WriteLine(f(2)); } }
