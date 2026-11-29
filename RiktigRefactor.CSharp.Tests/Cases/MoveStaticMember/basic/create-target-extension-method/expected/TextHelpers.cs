namespace Shop;

internal static class TextHelpers
{
    public static string Shout(this string text) => text.ToUpperInvariant() + "!";
}
