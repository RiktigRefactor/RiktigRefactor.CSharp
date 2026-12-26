using System.Linq.Expressions;

class Order
{
    public int /*|*/Total => 3;
}

class Program
{
    static void Main()
    {
        var total = Expression.Lambda<System.Func<int>>(Expression.Property(Expression.Constant(new Order()), "total")).Compile();
        if (total() != 3)
        {
            throw new System.Exception("The expression tree finds the property by its name in another case.");
        }
    }
}
