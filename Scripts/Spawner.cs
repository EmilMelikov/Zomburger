using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] spawnObjects;
    public Transform[] spawnPos;
    public float delay;
    private void Start()
    {
        StartCoroutine(SpawnObjects());
    }
    private IEnumerator SpawnObjects()
    {
        while (true)
        {
            yield return new WaitForSeconds(4f);
            int randomItems = Random.Range(0, spawnObjects.Length);
            int randomPosition = Random.Range(0, spawnPos.Length);
            GameObject item = Instantiate(spawnObjects[randomItems], spawnPos[randomPosition].position, Quaternion.identity);
            Destroy(item, 12f);
            //yield return new WaitForSeconds(delay);
            //int random = Random.Range(0, spawnPos.Length);
            //Instantiate(spawnObjects, spawnPos[random].position , Quaternion.identity);
        }
    }
}