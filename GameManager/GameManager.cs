using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int maxLightSpawns = 10;

    private Queue<GameObject> lightSpawnQueue = new Queue<GameObject>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RegisterLightSpawn(GameObject lightSpawn)
    {
        lightSpawnQueue.Enqueue(lightSpawn);

        if (lightSpawnQueue.Count > maxLightSpawns)
        {
            GameObject oldestLightSpawn = lightSpawnQueue.Dequeue();
            Destroy(oldestLightSpawn);
        }
    }
}
