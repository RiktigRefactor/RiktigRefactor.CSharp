if (Shop.Order./*|*/Make() != "other" || Shop.Pricing.Show() != "object")
{
    throw new System.Exception("wrong result");
}
