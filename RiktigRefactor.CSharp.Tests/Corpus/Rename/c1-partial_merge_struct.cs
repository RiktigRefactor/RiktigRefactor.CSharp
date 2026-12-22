// ATTACK a B
partial struct /*@a*/A { public int I; }
partial struct B { public long J; }
class P { static unsafe void Main() { System.Console.WriteLine(sizeof(A) + " " + sizeof(B)); } }
