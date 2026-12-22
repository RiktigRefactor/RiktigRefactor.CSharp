// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
using System;
class P
{   // opening brace comment
    // section header for A and B

    /// <summary>doc A</summary>
    [Obsolete("a")] // trailing attr comment
    public static int /*@a*/A() => 1; // trailing A

    /* block before B */ public static int /*@b*/B() => 2; /* block after B */ public static int Keep() => 0; // trailing Keep
    // comment about C
    public static int /*@c*/C()
    {
        // inner comment
        return 3; /* inner block */
    } // closing C
    // dangling comment at end of P
    public static int /*@d*/D() => 4; public static int /*@e*/E() => 5;
    // really last comment
}
#pragma warning disable CS0618
class Prog { static void Main() { Console.WriteLine(P.A() + P.B() + P.C() + P.D() + P.E() + P.Keep()); } }
//// FILE Q.cs
// file header
class Q { // q open
    // only comment in Q
} // q close
// file footer
