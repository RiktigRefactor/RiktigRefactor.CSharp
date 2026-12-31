// ATTACK a Outer.Q
// ATTACK b Q2
// ATTACK c Q3
// ATTACK d Q4
using System; using System.Runtime.CompilerServices;
class P { public static void /*@a*/A() => Console.WriteLine("A"); public static void /*@b*/B() => Console.WriteLine("B"); public static void /*@c*/C() => Console.WriteLine("C"); public static void /*@d*/D() => Console.WriteLine("D"); static void Main() { A(); B(); C(); D(); RuntimeHelpers.RunClassConstructor(typeof(P).TypeHandle); RuntimeHelpers.RunClassConstructor(typeof(Q3).TypeHandle); } }
class Outer { static Outer() => Console.WriteLine("outer"); public class Q { } }
class Q2 : G<Q2> { } class G<T> { public static T? X = Lg("G<T>"); static T? Lg(string s) { Console.WriteLine(s); return default; } static G() { } }
class Q3 { static int Z = Lg(); static int Lg() { Console.WriteLine("Q3 init"); return 1; } }
interface I4 { static int Z = Lg(); static int Lg() { Console.WriteLine("I4"); return 1; } static I4() { } void M() { } } class Q4 : I4 { }
