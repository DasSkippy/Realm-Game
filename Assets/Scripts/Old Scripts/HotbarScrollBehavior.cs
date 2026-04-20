using UnityEngine;

public class HotbarScrollBehavior : MonoBehaviour
{
    public GameObject[] slots;
    private int currentSlot = 1;
    public float percentEnlarge;

    private void Start()
    {
        slots[currentSlot - 1].transform.localScale *= percentEnlarge;
    }

    private void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll > 0f)
            ScrollUp();
        else if (scroll < 0f)
            ScrollDown();
    }

    private void ScrollUp()
    {
        int previousSlot = currentSlot;
        currentSlot++;
        if (currentSlot >= 5)
            currentSlot = 1;
        Highlight(previousSlot);
    }

    private void ScrollDown()
    {
        int previousSlot = currentSlot;
        currentSlot--;
        if (currentSlot <= 0)
            currentSlot = 4;
        Highlight(previousSlot);
    }

    private void Highlight(int previousSlot)
    {
        slots[previousSlot - 1].transform.localScale /= percentEnlarge;

        slots[currentSlot - 1].transform.localScale *= percentEnlarge;
    }
}
