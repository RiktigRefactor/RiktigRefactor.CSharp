// ATTACK a Finalize
using System;
class P { static void Main() { new D().G(); Console.WriteLine(typeof(D).GetMethod("Finalize", (System.Reflection.BindingFlags)52)!.GetBaseDefinition().DeclaringType); } }
class C { protected virtual void /*@a*/F() { Console.WriteLine("F"); } public void G() => F(); }
class D : C { ~D() { } }
