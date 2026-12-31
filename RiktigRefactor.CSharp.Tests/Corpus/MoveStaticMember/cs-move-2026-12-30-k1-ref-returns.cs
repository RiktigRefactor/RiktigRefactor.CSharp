// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
class P { internal static int[] A = new int[3]; public static ref int /*@a*/R(int i) => ref A[i]; public static ref readonly int /*@b*/RR(in int i) => ref i; public static ref int /*@c*/X => ref A[0]; static void Main() { R(1) = 5; X = 3; ref int z = ref X; z++; int q = 3; ref readonly int w = ref RR(in q); q = 8; Console.WriteLine(w + A[0] + A[1]); Console.WriteLine(RR(5)); } }
class Q { }
