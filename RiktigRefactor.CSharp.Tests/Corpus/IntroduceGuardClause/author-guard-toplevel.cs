// ATTACK a -
// ATTACK b -
using System;
/*@a*/if (args.Length > 0)
{
    return;
}
else
{
    Console.WriteLine(1);
}
/*@b*/if (args.Length == 0)
{
    Console.WriteLine(2);
}
return;
