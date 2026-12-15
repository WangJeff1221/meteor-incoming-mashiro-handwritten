using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    // 血量和图标
    public int health = 3;
    public GameObject[] hearts;
    // 游戏管理脚本
    public GameManager gameManager;
    // 无敌时间
    public float safeSeconds = 1f;
    float safeUntil;
    public int shield;
    // 受伤提示和动画
    public GameObject damagePanel;
    Animator animator;

    // 受伤
    public void TakeDamage(int amount)
    {
        if (Time.time < safeUntil) return;
        safeUntil = Time.time + safeSeconds;
        if (shield > 0) { shield--; return; }
        health -= amount;
        // 受伤动作和红屏
        animator = GetComponentInChildren<Animator>();
        animator.SetTrigger("Hurt");
        damagePanel.SetActive(true);
        Invoke("HideDamage", 0.3f);
        if (health >= 0)
        {
            hearts[health].SetActive(false);
        }
        if (health <= 0)
        {
            gameManager.Finish("Mashiro fainted");
        }
    }
    // 关掉受伤提示
    void HideDamage()
    {
        damagePanel.SetActive(false);
    }
}
