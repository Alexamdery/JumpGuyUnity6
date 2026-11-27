using System;
using UnityEngine;

public class ScrollingObject : MonoBehaviour
{
    [SerializeField]
    private float scrollSpeed, minXValue, maxXValue;

    void Update()
    {
        ScrollObject();
    }

    private void OnBecameInvisible()
    {
        if (transform.localPosition.x < 0)
        {
            Destroy(gameObject);
        }
    }

    private void ScrollObject()
    {
        Vector3 t = new Vector3((scrollSpeed * Time.deltaTime), 0, 0) + transform.localPosition;
        transform.localPosition = t;
    }
}
