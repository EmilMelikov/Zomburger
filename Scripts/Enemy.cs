using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Transform player;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float lifeTime;
    private Rigidbody rb;
    [SerializeField] private GameObject deadZombie;
    [SerializeField] private GameObject bulletPrefab;
    private bool check = true;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.FindWithTag("Player").transform;
        Destroy(gameObject,lifeTime);
    }
    void Update()
    {
            Follow();
    }
    void Follow()
    {
        if (PlayerPrefs.GetInt("solid") == 1 && check)
        {
            check = false;
            StartCoroutine(ShootAutomatically());
        }
        Vector3 direction = player.position - transform.position;
        if (direction.magnitude > 1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }
    }
    public void Dead()
    {
        Instantiate(deadZombie, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
    IEnumerator ShootAutomatically()
    {
        while (true) 
        {
            Shoot();
            yield return new WaitForSeconds(5f);
        }
    }
    void Shoot()
    {
        GameObject craftBullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
        Destroy(craftBullet, 3f);
    }
}
