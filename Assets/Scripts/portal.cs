using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class portal : MonoBehaviour
{
    public CrystalAnalyzer analyzer;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Player"))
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
        GameStatus.Instance.PlayTransitionSound();
        yield return null; // wait 1 frame
        SceneManager.LoadScene(scene);
    }
}
