var file = Second.Locate();
if (file != "Second.cs")
{
    throw new System.Exception($"Got {file}.");
}
