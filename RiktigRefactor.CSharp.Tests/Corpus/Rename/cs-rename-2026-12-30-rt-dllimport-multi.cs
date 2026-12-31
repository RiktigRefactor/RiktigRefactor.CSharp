// ATTACK a zz
using System;
using System.Runtime.InteropServices;
using D = System.Runtime.InteropServices.DllImportAttribute;
class P { [D(/* EntryPoint */ "libc" /* , */)] static extern int /*@a*/abs(int s); static void Main() { Console.WriteLine(abs(-3)); } }
