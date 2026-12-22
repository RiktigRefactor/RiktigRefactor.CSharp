// ATTACK a IB
partial interface /*@a*/IA { void M() => System.Console.WriteLine("IA.M"); }
partial interface IB { void N() => System.Console.WriteLine("IB.N"); }
class C : IA, IB { }
class P { static void Main() { object c = new C(); ((IA)c).M(); ((IB)c).N(); System.Console.WriteLine(typeof(IA) == typeof(IB)); } }
