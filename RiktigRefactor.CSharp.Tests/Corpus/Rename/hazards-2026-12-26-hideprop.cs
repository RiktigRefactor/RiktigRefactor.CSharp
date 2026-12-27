// ATTACK a Value
// ATTACK b Value
// ATTACK c Name
using System;
class A { public virtual string Value => "A.Value"; public string Name = "A.Name"; }
class B : A { public string /*@a*/Text => "B.Text"; public string /*@c*/Title = "B.Title"; }
interface I { string Value { get; } }
class C : A, I { public string /*@b*/Text => "C.Text"; }
class P { static void Main() { Console.WriteLine(new B().Value + new B().Text + new B().Name + new B().Title); Console.WriteLine(((I)new C()).Value + ((A)new C()).Value); } }
