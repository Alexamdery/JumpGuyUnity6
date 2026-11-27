using UnityEngine;

[CreateAssetMenu(fileName = "Spawnable", menuName = "Scriptable Objects/Spawnable")]
public class Spawnable : ScriptableObject
{
    public Vector3 spawnPoint;
    public GameObject toSpawn;
    public float spawnDelay;
}
