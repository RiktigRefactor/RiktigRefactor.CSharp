// ATTACK a second
// ATTACK b second
// ATTACK c second
using System;
int x = args.Length; Console.WriteLine(x);
/*@a*/x = 2;
Console.WriteLine(x);
if (x == 2) { /*@b*/x = 3; Console.WriteLine(x); }
int y = 1; F(); void F() => Console.WriteLine(y);
/*@c*/y = 3; Console.WriteLine(y);
