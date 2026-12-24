class Program
{
    public static int Twice(int /*|*/number)
    {
        return number * 2;
    }

    static void Main()
    {
        System.Linq.Expressions.Expression<System.Func<int>> tree = () => Twice(3);
        if (!tree.ToString().Contains("3"))
        {
            throw new System.Exception("The tree shows the argument: " + tree);
        }
    }
}
