namespace RealmGame.Event
{
    public class InteractWithPickupItemContextParameters : InteractContextParameters
    {
        public PickupItem Item;
        public InteractWithPickupItemContextParameters(PickupItem i)
        {
            this.Item = i;
        }
    }
}