using RealmGame;
using RealmGame.Event;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Button : MonoBehaviour, IInteractable
{
    private Animator myAnimator;
    public CrystalAnalyzer analyzer;
    private GameStatus gameStatus;

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
        gameStatus = FindFirstObjectByType<GameStatus>();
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
            gameStatus.Save();
            StartCoroutine(DelayedLoad(scene));
        }
    }

    IEnumerator DelayedLoad(string scene)
    {
        yield return null; // wait 1 frame
        SceneManager.LoadScene(scene);
    }
}
