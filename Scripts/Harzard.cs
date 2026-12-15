using UnityEngine;

public class Harzard : MonoBehaviour
{
    Transform player;
    void Start()
    {
        player = GameObject.FindWithTag("Mashiro").transform;
    }
    // 砸到掉血
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mashiro"))
        {
            other.GetComponent<PlayerHealth>().TakeDamage(2);
        }
    }
    void Relocate()
    {
        transform.position = player.position;
        Vector3 camp = GameObject.FindWithTag("Shelter").transform.position;
        if (Vector3.Distance(transform.position, camp) < 6f) transform.position = camp + (transform.position - camp).normalized * 6f;
    }
}