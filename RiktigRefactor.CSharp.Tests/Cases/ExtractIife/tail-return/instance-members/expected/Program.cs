using System;

class Program
{
    int count;

    int Next()
    {
        return ((Func<Program, int>)(static (@this) =>
        {
            if (@this.count == 2)
            {
                return @this.count;
            }

            @this.count++;
            return @this.count;
        }))(this);
    }

    static void Main()
    {
        var program = new Program();
        if (program.Next() != 1 || program.Next() != 2 || program.Next() != 2)
        {
            throw new Exception("The counter should stop at 2.");
        }
    }
}
