using System;

class Program
{
    static void Main()
    {
        var total = 3;
#if !FEATURE // without the feature
        // adds one
        total++;
#endif // !FEATURE
        if (total != 4) throw new Exception();
    }
}
