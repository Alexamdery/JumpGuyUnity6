using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private Spawner spawner;

    [SerializeField]
    private Player playerPrefab;

    [SerializeField]
    private GameObject[] objectsToHideOnStart;
    [SerializeField]
    private GameObject[] objectsToShowOnStart;

    private bool canSpawn;

    private bool gameOn;

    private float score = 0;

    private static GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (GameManager.gameManager != null)
        {
            Destroy(this.gameObject);
        } else
        {
            GameManager.gameManager = this;
        }

        gameOn = false;
        canSpawn = false;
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

    private void FixedUpdate()
    {
        // score advances every frame
        if (gameOn)
        {
            score++;
        }
    }

    public static void startGame()
    {
        // reset the score
        gameManager.score = 0;

        // enable our things
        gameManager.canSpawn = true;
        gameManager.gameOn = true;


        // hide the start screen
        foreach (GameObject hideObject in gameManager.objectsToHideOnStart)
        {
            hideObject.SetActive(false);
        }

        // show all our in game ui
        foreach(GameObject hideObject in gameManager.objectsToShowOnStart)
        {
            hideObject.SetActive(true);
        }
    }

    public static void stopGame()
    {
        // kill everything
        gameManager.StopAllCoroutines();
        gameManager.spawner.KillAll();

        // disable our things
        gameManager.canSpawn = false;
        gameManager.gameOn = false;

        // hide all our in game ui
        foreach (GameObject hideObject in gameManager.objectsToShowOnStart)
        {
            hideObject.SetActive(false);
        }

        // show our start screen
        foreach (GameObject hideObject in gameManager.objectsToHideOnStart)
        {
            hideObject.SetActive(false);
        }

    }

    void onDoneSpawning()
    {
        canSpawn = true;
    }
}
