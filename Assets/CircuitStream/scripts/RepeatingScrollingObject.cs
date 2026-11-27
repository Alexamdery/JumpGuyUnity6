using System;
using UnityEngine;

public class RepeatingScrollingObject : MonoBehaviour
{
    [SerializeField]
    private float scrollSpeed, minXValue, maxXValue;

    void Update()
    {
        ScrollObject();
    }

    private void ScrollObject()
    {
        Vector3 t = new Vector3((scrollSpeed * Time.deltaTime), 0, 0) + transform.localPosition;
        transform.localPosition = t;

        if (t.x < minXValue)
        {
            t = new Vector3(maxXValue, transform.localPosition.y, transform.localPosition.z);
            transform.localPosition = t;
        }

        if (t.x > maxXValue)
        {
            t = new Vector3(minXValue, transform.localPosition.y, transform.localPosition.z);
            transform.localPosition = t;
        }
    }
}
