namespace RealmGame
{
    public class InventoryEntry
    {
        public Item Item;
        public int Amount;

        public InventoryEntry(Item i, int a)
        {
            Item = i;
            Amount = a;
        }

        public InventoryEntry(Item i)
        {
            Item = i;
            Amount = 1;
        }
    }
}