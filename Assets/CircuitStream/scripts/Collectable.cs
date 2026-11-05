using UnityEngine;

public class Collectable : ScrollingObject
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Collect();
        }
    }
    public void Collect()
    {
        Destroy(gameObject);
    }
}
