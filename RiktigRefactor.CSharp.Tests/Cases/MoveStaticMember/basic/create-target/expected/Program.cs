if (Shop.Order.Total([4m, 4m]) != 10m)
{
    throw new System.Exception("wrong total");
}

if (Shop.Pricing.Tax([4m]) != 1m)
{
    throw new System.Exception("wrong tax");
}
