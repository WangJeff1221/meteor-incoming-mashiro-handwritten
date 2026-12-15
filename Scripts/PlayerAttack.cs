using UnityEngine;
using UnityEngine.UI;

public class PlayerAttack : MonoBehaviour
{
    // 体力
    public float stamina = 100f;
    public float cost = 25f;
    public float recover = 12f;
    public Image staminaFill;
    // 范围
    public float roarRadius = 4.2f;
    public float biteRadius = 1.3f;
    Animator animator;
    public GameObject roarEffect;
    public GameObject biteEffect;
    public AudioSource roarSound;
    public AudioSource biteSound;
    public Progress progress;
    public Transform aimArrow;
    public Effects effects;

    // 找到动画组件
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // 暂停时什么都不做
        if (Time.timeScale == 0f) return;
        // 算出鼠标在地面上的方向
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane ground = new Plane(Vector3.up, transform.position);
        ground.Raycast(ray, out float distance);
        Vector3 aim = ray.GetPoint(distance) - transform.position;
        aim.y = 0f;
        // 箭头指向鼠标
        aimArrow.rotation = Quaternion.LookRotation(aim);
        // 恢复体力
        stamina = Mathf.Clamp(stamina + recover * Time.deltaTime, 0f, 100f);
        // 鼠标按键
        if (Input.GetMouseButtonDown(0)) Roar();
        if (Input.GetMouseButtonDown(1)) Bite();
        // 更新体力条
        staminaFill.fillAmount = stamina / 100f;
    }

    // 咆哮：推开周围的敌人
    void Roar()
    {
        if (stamina < cost) return;
        stamina -= cost;
        transform.forward = aimArrow.forward;
        animator.SetTrigger("Roar");
        roarSound.Play();
        roarEffect.SetActive(false);
        roarEffect.SetActive(true);
        foreach (Collider crow in Physics.OverlapSphere(transform.position, roarRadius))
        {
            if (crow.CompareTag("Small Cornet"))
            {
                Vector3 away = (crow.transform.position - transform.position).normalized;
                Enemy foe = crow.GetComponent<Enemy>();
                foe.knock = away * 12f * foe.push;
                effects.Hit(crow.transform.position);
                foe.health -= 0.5f;
                if (foe.health <= 0f)
                {
                    effects.Defeat(crow.transform.position);
                    Destroy(crow.gameObject);
                    progress.AddXp(foe.xp);
                }
            }
        }
    }

    // 撕咬：消灭面前的敌人
    void Bite()
    {
        if (stamina < cost) return;
        stamina -= cost;
        transform.forward = aimArrow.forward;
        animator.SetTrigger("Bite");
        biteEffect.SetActive(false);
        biteEffect.SetActive(true);
        biteSound.Play();
        Vector3 front = transform.position + transform.forward * 1.2f;
        foreach (Collider enemy in Physics.OverlapSphere(front, biteRadius))
        {
            if (enemy.CompareTag("Small Cornet"))
            {
                Enemy foe = enemy.GetComponent<Enemy>();
                foe.health -= 2f;
                effects.Hit(enemy.transform.position);
                if (foe.health <= 0f)
                {
                    effects.Defeat(enemy.transform.position);
                    Destroy(enemy.gameObject);
                    progress.AddXp(foe.xp);
                }
            }
        }
    }
}