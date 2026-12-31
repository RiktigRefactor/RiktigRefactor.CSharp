// ATTACK a Q
using System; using System.ComponentModel;
class P { public static event EventHandler? /*@a*/AChanged; public static event EventHandler<PropertyChangedEventArgs>? StaticPropertyChanged; public static int A; public static void S() { AChanged?.Invoke(null, EventArgs.Empty); StaticPropertyChanged?.Invoke(null, new("A")); } static void Main() { S(); Console.WriteLine("d"); } }
class Q { }
