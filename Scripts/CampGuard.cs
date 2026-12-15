using UnityEngine;

public class CampGuard : MonoBehaviour
{
    public float reach = 3.1f;
    public float waitTime = 0.65f;
    float timer;
    Animator animator;
    public Effects effects;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // 还在冷却就等
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        // 找范围内的一只
        foreach (Collider enemy in Physics.OverlapSphere(transform.position, reach))
        {
            if (enemy.CompareTag("Small Cornet"))
            {
                effects.Defeat(enemy.transform.position);
                Destroy(enemy.gameObject);
                animator.SetTrigger("Strike");
                timer = waitTime;
                break;
            }
        }
    }
}