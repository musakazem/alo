using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnLight : MonoBehaviour
{
    public GameObject lightSpawn;
    public float maxSpawnDistance = 30f;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            SpawnObject();
        }        
    }

    void SpawnObject()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        GameObject spawn;
        if (Physics.Raycast(ray, out hit, maxSpawnDistance))
        {
            spawn = Instantiate(lightSpawn, hit.point, Quaternion.identity);
        } 
        else
        {
            Vector3 endpoint = ray.origin + (ray.direction * maxSpawnDistance);
            spawn = Instantiate(lightSpawn, endpoint, Quaternion.identity);    
        }

        GameManager.Instance.RegisterLightSpawn(spawn);
    }
}
