if (Shop.Order./*|*/Make() != "other" || Shop.Pricing.Zero() != 0)
{
    throw new System.Exception("wrong result");
}
