// ATTACK a String
// ATTACK b Q
using System;
using /*@a*/T = System.Text.StringBuilder; using /*@b*/I = (int A, int B);
class P { static void Main() { Console.WriteLine(new T("x").Length); Console.WriteLine(String.Join(",", 1, 2)); I i = (1, 2); Console.WriteLine(i.A); } }
