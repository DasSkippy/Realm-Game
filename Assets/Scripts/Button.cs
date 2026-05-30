using RealmGame;
using RealmGame.Event;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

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
            GameStatus.Instance.Save();
            GameStatus.Instance.gameObject.GetComponent<DimensionSave>().currentDimensionIndex = analyzer.activeCrystal.index;
            GameStatus.Instance.SaveLab();
            StartCoroutine(DelayedLoad(scene));
        }
    }

    IEnumerator DelayedLoad(string scene)
    {
        yield return null; // wait 1 frame
        SceneManager.LoadScene(scene);
    }
}
