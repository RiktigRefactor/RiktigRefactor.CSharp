using System.Diagnostics;

class Program
{
    static void Main()
    {
        int checks = 0;
        /*[*/Debug.Assert(checks++ == 0);/*]*/
        if (checks != 0)
        {
            throw new System.Exception("DEBUG is not defined, so the assertion and its argument are left out.");
        }
    }
}
