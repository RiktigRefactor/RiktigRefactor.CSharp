using System;
using System.Linq.Expressions;

class Program
{
    static void Main()
    {
        var /*|*/limit = 3;
        Expression<Func<int>> expression = () => limit;
        if (expression.Body is not MemberExpression)
        {
            throw new Exception("captured variable expected");
        }
    }
}
