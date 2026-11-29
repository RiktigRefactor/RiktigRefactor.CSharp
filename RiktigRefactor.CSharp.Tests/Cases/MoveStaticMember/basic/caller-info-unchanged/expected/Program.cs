var text = Pricing.Where();
if (text != "Where Order.cs 2 * 4 True")
{
    throw new System.Exception($"Got {text}.");
}
