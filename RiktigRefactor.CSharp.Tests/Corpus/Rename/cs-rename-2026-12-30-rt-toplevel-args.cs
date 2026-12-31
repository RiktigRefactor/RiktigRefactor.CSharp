// ATTACK a args
// ATTACK b args
using System;
int /*@a*/n = 3; Console.WriteLine(n);
Console.WriteLine(F(2));
static int F(int /*@b*/z) => z;
