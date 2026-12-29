using System;

class Program
{
    static void Main()
    {
        // why
        // ReSharper disable once ConvertToConstant.Local
        // more
        var total = 3;
        if (total != 3) throw new Exception();
    }
}
