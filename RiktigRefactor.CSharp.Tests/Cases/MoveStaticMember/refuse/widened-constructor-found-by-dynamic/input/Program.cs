dynamic value = 1;
if (Order.Describe() != "int" || new Order(value).Kind != "object")
{
    throw new System.Exception("Only Describe may call the private constructor.");
}
