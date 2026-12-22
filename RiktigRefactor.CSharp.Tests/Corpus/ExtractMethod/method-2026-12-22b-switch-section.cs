// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
using System;
class P
{
    static void Run(Action a) { Console.WriteLine("Action"); try { a(); } catch (Exception e) { Console.WriteLine(e.Message); } }
    static void Run(Func<int> a) { Console.WriteLine("Func"); try { a(); } catch (Exception e) { Console.WriteLine(e.Message); } }
    static void M(int k)
    {
        switch (k)
        {
            case 1:
                /*[a*/int z = 1; Console.WriteLine(z);/*]a*/
                break;
            case 2:
                z = 2; Console.WriteLine(z);
                break;
            case 3:
                /*[b*/Console.WriteLine("three");/*]b*/
                goto case 1;
            default:
                /*[c*/throw new Exception("dflt");/*]c*/
        }
    }
    static void Main()
    {
        M(1); M(2); M(3);
        try { M(4); } catch (Exception e) { Console.WriteLine(e.Message); }
        Run(() => { /*[d*/throw new Exception("t");/*]d*/ });
        int w;
        if (DateTime.Now.Year > 2000) /*[e*/w = 5;/*]e*/ else w = 6;
        Console.WriteLine(w);
        for (int i = 0; i < 2; i++) /*[f*/Console.WriteLine(i);/*]f*/
    }
}
