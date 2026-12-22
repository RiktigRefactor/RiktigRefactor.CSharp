// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
using System;
class P
{
    static void Main()
    {
        int a1=1,a2=2,a3=3,a4=4,a5=5,a6=6,a7=7,a8=8,a9=9,a10=10,a11=11,a12=12,a13=13,a14=14,a15=15,a16=16,a17=17;
        Console.WriteLine(/*[a*/a1+a2+a3+a4+a5+a6+a7+a8+a9+a10+a11+a12+a13+a14+a15+a16+a17/*]a*/);
        Console.WriteLine(/*[b*/a1+a2+a3+a4+a5+a6+a7+a8+a9+a10+a11+a12+a13+a14+a15+a16/*]b*/);
        /*[c*/a1++;a2++;a3++;a4++;a5++;a6++;a7++;a8++;a9++;/*]c*/
        Console.WriteLine(a1+a2+a3+a4+a5+a6+a7+a8+a9);
        /*[d*/a1++;a2++;a3++;a4++;a5++;a6++;a7++;a8++;a9++;a10++;a11++;a12++;a13++;a14++;a15++;a16++;/*]d*/
        Console.WriteLine(a1+a2+a3+a4+a5+a6+a7+a8+a9+a10+a11+a12+a13+a14+a15+a16);
    }
}
