// ATTACK a Sum
// ATTACK b Sum2
using System; using System.ComponentModel;
class X { public int /*@a*/Total { get; set; } = 1; public int /*@b*/Count { get; set; } = 2; }
class P { static void Main() { Console.WriteLine(TypeDescriptor.GetProperties(typeof(X))["Total"] is null); Console.WriteLine(TypeDescriptor.GetProperties(typeof(X)).Find("Count", true) is null); } }
