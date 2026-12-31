// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
unsafe class P { public static int /*@a*/F(int x) { int* p = &x; return *p; } public static int* /*@b*/X = null; public static int /*@c*/S => sizeof(nint); static void Main() { Console.WriteLine(F(3) + " " + (X == null) + S); } }
class Q { }
