using UnityEngine;

public class FloatUI : MonoBehaviour
{
    public float amount = 2f;     // pixels up
    public float interval = 0.5f; // time between switches

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
        InvokeRepeating(nameof(Toggle), interval, interval);
    }

    void Toggle()
    {
        if (transform.localPosition == startPos)
            transform.localPosition = startPos + new Vector3(0, amount, 0);
        else
            transform.localPosition = startPos;
    }
}