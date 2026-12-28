using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Spawner : MonoBehaviour
{
    public UnityEvent doneSpawning;

    [SerializeField]
    private Spawnable[] spawnables;

    [SerializeField]
    private Vector3 spawnPoint;
    private List<GameObject> spawned;

    private void Start()
    {
        spawned = new List<GameObject>();
    }

    public IEnumerator Spawn()
    {
        Debug.Log("Spawning thing!");
        Spawnable spawnable = spawnables[UnityEngine.Random.Range(0, spawnables.Length)];
        spawned.Add(Instantiate(spawnable.toSpawn, spawnPoint, Quaternion.identity));
        yield return new WaitForSeconds(spawnable.spawnDelay);
        doneSpawning.Invoke();
    }

    public void KillAll()
    {
        foreach(GameObject obj in spawned) {
            Destroy(obj);
        }
    }
}
