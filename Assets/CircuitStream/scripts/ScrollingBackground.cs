using System.Linq.Expressions;
using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField]
    float scrollSpeed;

    private MeshRenderer meshRenderer;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();

        if (meshRenderer == null)
        {
            Debug.LogError("No mesh Render in bg");
        }
    }

    // Update is called once per frame
    void Update()
    {
        meshRenderer.material.mainTextureOffset += new Vector2(Time.deltaTime * scrollSpeed, 0);
    }
}
