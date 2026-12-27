// ATTACK a Run
// ATTACK b Run
// ATTACK c Name
using System;
interface I { void Run() => Console.WriteLine("I.Run"); string Name => "I.Name"; }
abstract class A { public void /*@a*/Go() => Console.WriteLine("A.Go"); }
class B : A, I { }
class C : I { void /*@b*/Priv() => Console.WriteLine("C.Priv"); public static string /*@c*/Nm => "static"; public void Do() => Priv(); }
class P { static void Main() { ((I)new B()).Run(); new B().Go(); ((I)new C()).Run(); new C().Do(); Console.WriteLine(((I)new C()).Name + C.Nm); } }
