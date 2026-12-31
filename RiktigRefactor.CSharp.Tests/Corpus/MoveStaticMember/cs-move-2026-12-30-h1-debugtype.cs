// ATTACK a Q
using System; using System.ComponentModel; using System.Globalization;
class P { public static object /*@a*/Convert(object o) => o; [AmbientValue(typeof(int), "5"), TypeConverter("P")] public int A { get; set; } static void Main() => Console.WriteLine(TypeDescriptor.GetProperties(typeof(P))["A"]!.Name + Convert(1)); }
class Q { }
