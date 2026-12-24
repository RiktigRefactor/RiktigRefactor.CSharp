// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Collections.Generic;
class P
{
    static void T(object s) => Console.WriteLine(s);
    static int héllo = 1, 变量 = 2, \u0061b = 3;
    static void Run(bool c)
    {
        var d = new Dictionary<string, List<List<int>>>();
        if (c)
        {
            T("😀😀😀 } else { 𝔘𝔫𝔦");   /* 😀 } */ T('}'); T('"'); T("//"); T("/*");
        }
        else
        {
            T(@"""}"" 😀"); T($"{{{héllo}}}"); T('\''); T("\"}");
        }
        /* 😀𝔘 */ /*@a*/T("A😀" + "😊".Length + "é" + 变量);
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@b*/T(d.Count > 0 ? d["k"][0][0] >> 1 >>> 2 : ab << 3);
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@c*/T($@"{{ {(c ? @"}""{" : $"{'}'}{"\"}"}")} }} 😀 {变量,-3:D2}|");
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@d*/T(1 is > 0 and < 5 or 7 ? c is true or not false : d is { Count: >= 0 } and not null);
        if (c)
        {
            	T("t");	// tab
        }
        else
        {
                T("e");
        }
	    /*@e*/T((object)héllo is int and var h ? h : -héllo);
    }
    static void Main() { Run(true); Run(false); }
}
