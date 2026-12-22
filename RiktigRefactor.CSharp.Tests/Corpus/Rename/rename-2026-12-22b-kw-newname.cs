// ATTACK a class
// ATTACK b @class
// ATTACK c int
// ATTACK d @int
// ATTACK e \u0041b
// ATTACK f x-y
// ATTACK g 1x
// ATTACK h 
// ATTACK i @
// ATTACK j ábc
// ATTACK k this
// ATTACK l base
// ATTACK m @b1
// ATTACK n String
// ATTACK o Console
// ATTACK p System
using System;
class P
{
    static int b1 = 100;
    static void Main()
    {
        int /*@a*/v1 = 1, /*@b*/v2 = 2, /*@c*/v3 = 3, /*@d*/v4 = 4, /*@e*/v5 = 5, /*@f*/v6 = 6, /*@g*/v7 = 7, /*@h*/v8 = 8, /*@i*/v9 = 9, /*@j*/v10 = 10;
        int /*@k*/v11 = 11, /*@l*/v12 = 12, /*@m*/v13 = 13, /*@n*/v14 = 14, /*@o*/v15 = 15, /*@p*/v16 = 16;
        Console.WriteLine(v1 + v2 + v3 + v4 + v5 + v6 + v7 + v8 + v9 + v10 + v11 + v12 + v13 + v14 + v15 + v16 + b1);
        System.Console.WriteLine(String.Join(",", new[] { v14, v15, v16 }));
    }
}
