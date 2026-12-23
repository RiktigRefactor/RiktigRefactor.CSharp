using System;
using System.Linq.Expressions;

class Program
{
    static string Run(int points)
    {
        var result = "";
        Expression<Func<int>> read = () => points;
        /*|*/if (points == 0)
        {
            result += "A";
            Expression.Lambda<Action>(Expression.Assign(read.Body, Expression.Constant(1))).Compile()();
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
