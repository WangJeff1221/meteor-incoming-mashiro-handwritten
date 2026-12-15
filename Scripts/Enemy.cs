using UnityEngine;

public class Enemy : MonoBehaviour
{
    // 速度和目标
    public float speed = 2.9f;
    Transform target;
    public Vector3 knock;
    public float health = 1f;
    public float push = 1f;
    public int xp = 1;
    public bool charger;
    float chargeTimer = 4f;

    // 找到目标
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Mashiro").transform;
    }

    // 追目标
    void Update()
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0;
        if (charger)
    {
        chargeTimer -= Time.deltaTime;
        if (chargeTimer < 0f) chargeTimer = 4f;
        if (chargeTimer < 0.6f)
        {
            transform.position += transform.forward * speed * 4f * Time.deltaTime;
            return;
        }
        if (chargeTimer < 1.4f) return;
    }
        transform.position += direction.normalized * speed * Time.deltaTime;
        transform.position += knock * Time.deltaTime;
        knock = Vector3.Lerp(knock, Vector3.zero, 8f * Time.deltaTime);
        if (direction != Vector3.zero)
        {
            transform.forward = direction;
        }
    }

    // 碰到目标
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mashiro"))
        {
            other.GetComponent<PlayerHealth>().TakeDamage(1);
            transform.position -= transform.forward * 3f;
        }
    }
}
