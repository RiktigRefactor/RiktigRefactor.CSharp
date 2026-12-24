class Point(int x, int y)
{
    public int X { get; } = x;

    public int Y { get; } = y;
}

namespace Shop
{
    static class PointParts
    {
        public static void Deconstruct(this Point point, out int first, out int second) => (first, second) = (point.X, point.Y);
    }

    static class Order
    {
        public static int /*|*/FirstSum(Point[] points)
        {
            var sum = 0;
            foreach (var (first, _) in points)
            {
                sum += first;
            }

            return sum;
        }
    }
}

namespace Billing
{
    static class PointParts
    {
        public static void Deconstruct(this Point point, out int first, out int second) => (first, second) = (point.Y, point.X);
    }

    static class Rules
    {
        public static int /*keep:|*/LeadSum(Point[] points)
        {
            var sum = 0;
            foreach (var (first, _) in points)
            {
                sum += first;
            }

            return sum;
        }
    }
}

class Program
{
    static void Main()
    {
        if (Shop.Order.FirstSum([new Point(1, 2)]) != 1)
        {
            throw new System.Exception("wrong part");
        }
    }
}
