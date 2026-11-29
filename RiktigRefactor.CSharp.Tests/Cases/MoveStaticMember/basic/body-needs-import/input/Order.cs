using System.Text;
using Shop.Extensions;

namespace Shop;

public static class Order
{
    public static string Describe(string name)
    {
        var builder = new StringBuilder(name);
        return builder.GetType().Name + ":" + builder.ToString().Shout();
    }
}
