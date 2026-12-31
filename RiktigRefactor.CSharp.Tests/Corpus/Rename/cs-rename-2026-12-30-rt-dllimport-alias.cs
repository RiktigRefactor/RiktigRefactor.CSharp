// ATTACK a zz
using System;
using D = System.Runtime.InteropServices.DllImportAttribute;
class P { [Obsolete, D("libc", SetLastError = true)] static extern int /*@a*/abs(int s); static void Main() {
#pragma warning disable
Console.WriteLine(abs(-3)); } }
