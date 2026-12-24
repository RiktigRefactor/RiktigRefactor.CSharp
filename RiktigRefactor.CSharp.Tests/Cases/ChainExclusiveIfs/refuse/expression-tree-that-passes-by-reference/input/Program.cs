using System;
using System.Linq.Expressions;

class Program
{
    static void SetToOne(ref int number) => number = 1;

    delegate void Setter(ref int number);

    static string Run(int points)
    {
        var result = "";
        Setter setter = SetToOne;
        Expression<Action> write = () => setter(ref points);
        /*|*/if (points == 0)
        {
            result += "A";
            write.Compile()();
        }
        if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        if (Run(0) != "AB")
        {
            throw new Exception(Run(0));
        }
    }
}
