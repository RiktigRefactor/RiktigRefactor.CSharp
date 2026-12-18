if (Order.Describe() != "int" || new Order(1).Kind != "object")
{
    throw new System.Exception("Only Describe may call the private constructor.");
}
