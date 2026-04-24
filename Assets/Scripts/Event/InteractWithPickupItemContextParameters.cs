namespace RealmGame.Event
{
    public class InteractWithPickupItemContextParameters : InteractContextParameters
    {
        public bool SetActive;
        public InteractWithPickupItemContextParameters(bool setActive)
        {
            this.SetActive = setActive;
        }
    }
}