// ATTACK a Sum
// ATTACK b count
// ATTACK c Thing
using System; using System.Reflection;
class Order { public int /*@a*/Total => 1; public int /*@b*/Size => 2; public int Count => 3; }
class /*@c*/Item { }
class P { static void Main() {
 Console.WriteLine(typeof(Order).GetProperty("total", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance)?.GetValue(new Order()));
 try { Console.WriteLine(typeof(Order).GetProperty("COUNT", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance)?.GetValue(new Order())); } catch (Exception e) { Console.WriteLine(e.GetType()); }
 Console.WriteLine(typeof(P).Assembly.GetType("item", false, true) is null);
} }
