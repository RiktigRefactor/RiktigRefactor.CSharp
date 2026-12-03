using System;
/*|*/using System.Text;

class Program
{
    static void Main()
    {
#if NEVER_DEFINED
        var builder = new StringBuilder();
#endif
        if (1 + 1 != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
