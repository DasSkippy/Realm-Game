using RealmGame;
using RealmGame.Event;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Button : MonoBehaviour, IInteractable
{
    private Animator myAnimator;
    public CrystalAnalyzer analyzer;

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
    }
    
    public virtual void OnInteract(InteractContextParameters p)
    {
        myAnimator.SetTrigger("Press");
        Teleport();
    }

    private void Teleport()
    {
        if(analyzer.loaded)
        {
            string scene = analyzer.GetScene();
            SceneManager.LoadScene(scene);
        }
    }
}
