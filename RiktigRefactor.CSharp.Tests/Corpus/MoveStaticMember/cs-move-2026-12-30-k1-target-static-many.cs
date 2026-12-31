// ATTACK a Q
// ATTACK b Q
using System;
class P { public static int /*@a*/X; public static int /*@b*/Y = 5; static void Main() { X = 2; Console.WriteLine(X + Y + Q.Z); } }
static class Q { public static int Z = 1; public const int C = 3; }
