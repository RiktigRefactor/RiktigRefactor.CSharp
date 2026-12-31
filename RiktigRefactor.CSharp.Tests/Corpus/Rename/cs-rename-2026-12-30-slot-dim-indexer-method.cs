// ATTACK a get_Item
using System;
interface I { int this[int i] => 1; }
class A : I { public virtual int /*@a*/N(int i) => 2; }
class P { static void Main() { Console.WriteLine(((I)new A())[0]); } }
