// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
class P { public static int /*@a*/field = 5; public static int /*@b*/G { get => @field; set => @field = value; } public static int /*@c*/value = 3; static void Main() { G = 8; Console.WriteLine(field + G + Q.Z + value); Q.Z = 5; Console.WriteLine(Q.Z); } }
class Q { public static int Z { get => field; set => field = value; } }
