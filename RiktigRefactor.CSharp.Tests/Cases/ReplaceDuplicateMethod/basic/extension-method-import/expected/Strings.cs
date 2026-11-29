namespace Text.Helpers
{
    public static class Strings
    {
        public static string Shout(this string text) => text.ToUpperInvariant() + "!";
    }
}
