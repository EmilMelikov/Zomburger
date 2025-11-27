using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dead : MonoBehaviour
{
    [SerializeField] private GameObject[] item;
    void Start()
    {
        Destroy(gameObject, 15f);
        StartCoroutine(CreateItem());
    }
    private IEnumerator CreateItem()
    {
        yield return new WaitForSeconds(10f);
        int random = Random.Range(0, item.Length);
        Instantiate(item[random], transform.position, Quaternion.identity);
    }
}
