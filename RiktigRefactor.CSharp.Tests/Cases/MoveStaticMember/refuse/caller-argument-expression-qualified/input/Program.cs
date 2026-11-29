var text = Order.Where();
if (text != "Rate")
{
    throw new System.Exception($"Got {text}.");
}
