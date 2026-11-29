namespace General
{
    public static class ObjectExtensions
    {
        public static string Kind(this object value) => "object";
    }
}

namespace Other
{
    public class Widget
    {
        public override string ToString() => "other";
    }

    public static class StringExtensions
    {
        public static string Kind(this string value) => "string";
    }
}
