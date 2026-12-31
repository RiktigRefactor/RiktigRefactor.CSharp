// ATTACK a ToString
using System;
using System.ComponentModel;
class A { public string /*@a*/F(int i) => "f"; } class P { static void Main() { Console.WriteLine(new A().F(1)); } }
