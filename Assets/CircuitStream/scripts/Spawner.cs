using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Spawner : MonoBehaviour
{
    public UnityEvent doneSpawning;

    [SerializeField]
    private Spawnable[] spawnables;


    [SerializeField]
    private Vector3 spawnPoint;
    public IEnumerator Spawn()
    {
        Debug.Log("Spawning thing!");
        Spawnable spawnable = spawnables[UnityEngine.Random.Range(0, spawnables.Length)];
        Instantiate(spawnable.toSpawn, spawnPoint, Quaternion.identity);
        yield return new WaitForSeconds(spawnable.spawnDelay);
        doneSpawning.Invoke();
    }
}
