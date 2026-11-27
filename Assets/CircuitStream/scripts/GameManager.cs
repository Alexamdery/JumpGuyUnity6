using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private Spawner spawner;

    private bool canSpawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canSpawn = true;
        spawner.doneSpawning.AddListener(onDoneSpawning);
    }

    // Update is called once per frame
    void Update()
    {
        if (canSpawn)
        {
            Debug.Log("Spawning...");
            StartCoroutine(spawner.Spawn());
            canSpawn = false;
        }
    }

    void onDoneSpawning()
    {
        canSpawn = true;
    }
}
