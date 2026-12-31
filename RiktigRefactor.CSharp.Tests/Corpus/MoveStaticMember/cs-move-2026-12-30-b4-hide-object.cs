// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
class P { public static bool /*@a*/Equals(int a, int b) => true; public static bool /*@b*/ReferenceEquals(string a, string b) => true; public static string /*@c*/ToString(int a) => "x"; public static int /*@d*/GetHashCode(int a) => 1; static void Main() { Console.WriteLine(Equals(1, 2) + "" + ReferenceEquals("a", "b") + ToString(1) + GetHashCode(1)); Console.WriteLine(new Q().T()); } }
class Q { public string T() => Equals(1, 2) + "" + ReferenceEquals("a", "b") + ToString()?.Length + new Q().Equals(null); }
