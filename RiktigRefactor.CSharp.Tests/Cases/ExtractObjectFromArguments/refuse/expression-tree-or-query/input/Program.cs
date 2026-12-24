class Program
{
    public static int /*|*/Twice(int number) => number * 2;

    static void Main()
    {
        System.Linq.Expressions.Expression<System.Func<int>> tree = () => Twice(3);
        if (tree.ToString() != "() => Twice(3)")
        {
            throw new System.Exception("The tree shows the call: " + tree);
        }
    }
}
