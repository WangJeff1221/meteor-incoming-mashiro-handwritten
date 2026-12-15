using TMPro;
using UnityEngine;

public class EggBasket : MonoBehaviour
{
    // 蛋的数量
    public int maxEggs = 3;
    int carried;
    int rescued;

    // 界面文字
    public TMP_Text basketText;
    public TMP_Text rescuedText;
    public GameObject[] eggIcons;
    public GameObject[] campEggs;
    public Animator michelle;
    public Progress progress;
    public Transform eggArrow;

    void Update()
    {
        // 找最近的蛋
        Transform nearest = null;
        foreach (GameObject egg in GameObject.FindGameObjectsWithTag("Dino Egg"))
        {
            if (nearest == null || Vector3.Distance(transform.position, egg.transform.position) < Vector3.Distance(transform.position, nearest.position))
            {
                nearest = egg.transform;
            }
        }
        // 箭头指向蛋
        eggArrow.gameObject.SetActive(nearest != null);
        if (nearest != null) eggArrow.LookAt(new Vector3(nearest.position.x, eggArrow.position.y, nearest.position.z));
    }
    // 碰到感应区
    void OnTriggerEnter(Collider other)
    {
        // 捡蛋
        if (other.CompareTag("Dino Egg") && carried < maxEggs)
        {
            carried++;
            if (other.name.Contains("Fire")) GetComponent<PlayerAttack>().roarRadius += 0.5f;
            if (other.name.Contains("Wind")) GetComponent<PlayerController>().speed += 0.6f;
            if (other.name.Contains("Rock")) GetComponent<PlayerHealth>().shield++;
            other.GetComponentInParent<Animator>().SetTrigger("Taken");
        }
        // 交蛋
        if (other.CompareTag("Shelter"))
        {
            progress.AddXp(carried * 2);
            rescued += carried;
            carried = 0;
            progress.CampUpgrade(rescued);
            michelle.SetTrigger("Receive");
        }
        // 更新文字
        for (int i = 0; i < eggIcons.Length; i++)
        {
        eggIcons[i].SetActive(i < carried);
        }
        for (int i = 0; i < campEggs.Length; i++)
        {
            campEggs[i].SetActive(i < rescued);
        }
        basketText.text = carried + "/" + maxEggs;
        rescuedText.text = rescued.ToString();
    }
}