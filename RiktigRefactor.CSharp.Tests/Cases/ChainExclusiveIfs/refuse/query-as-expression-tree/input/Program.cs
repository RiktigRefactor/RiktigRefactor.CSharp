using System;
using System.Linq;
using System.Linq.Expressions;

class Program
{
    static string Run(int points)
    {
        var result = "";
        var query = from number in new[] { 1 }.AsQueryable() select points;
        /*|*/if (points == 0)
        {
            result += "A";
            var selector = (LambdaExpression)((UnaryExpression)((MethodCallExpression)query.Expression).Arguments[1]).Operand;
            Expression.Lambda<Action>(Expression.Assign(selector.Body, Expression.Constant(1))).Compile()();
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
