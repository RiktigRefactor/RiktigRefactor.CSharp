var text = Order.Where();
if (!text.EndsWith("Rate", System.StringComparison.Ordinal))
{
    throw new System.Exception($"Got {text}.");
}
