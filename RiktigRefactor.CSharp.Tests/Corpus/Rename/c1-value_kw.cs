// ATTACK a value
// ATTACK b value
class C { int /*@a*/count = 1; static int /*@b*/sc; public int Count { get { return count; } set { count = value; sc = value * 2; } } public event System.Action E { add { count++; sc++; } remove { } } public int this[int i] { set { count = i + value; sc = value; } } public static int SC => sc; }
class P { static void Main() { var c = new C(); c.Count = 5; c.E += () => { }; c[1] = 10; System.Console.WriteLine(c.Count + " " + C.SC); } }
