using Shop.Extensions;
using System.Text;

namespace Shop;

public static class Pricing
{
    public static string Describe(string name)
    {
        var builder = new StringBuilder(name);
        return builder.GetType().Name + ":" + builder.ToString().Shout();
    }
}
