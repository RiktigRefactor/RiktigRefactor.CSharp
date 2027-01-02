public class Shelf<T>
{
    public struct Slot
    {
        public T Item;

        public override string ToString() => Item!.ToString()!;
    }
}
