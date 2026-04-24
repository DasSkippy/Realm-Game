using RealmGame.Event;

namespace RealmGame
{
    public interface IInteractable
    {
        virtual void OnInteract(InteractContextParameters p) {}
    }
}