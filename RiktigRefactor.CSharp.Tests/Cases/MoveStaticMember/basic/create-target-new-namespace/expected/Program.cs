if (Shop.Order.Total(8) != 10)
{
    throw new System.Exception("wrong total");
}

if (Shop.Billing.Pricing.Tax(4) != 1)
{
    throw new System.Exception("wrong tax");
}
