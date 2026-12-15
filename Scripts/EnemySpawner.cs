using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // 敌人和玩家
    public GameObject[] enemyPrefabs;
    public Transform player;
    public float distance = 14f;
    // 表格和计时
    string[] rows;
    float timer;
    float elapsed;

    // 读表格
    void Start()
    {
        rows = Resources.Load<TextAsset>("Data/waves").text.Trim().Split('\n');
    }

    // 计时和刷怪
    void Update()
    {
        elapsed += Time.deltaTime;
        timer -= Time.deltaTime;
        // 找到现在用哪一行
        float interval = 3f;
        int max = 4;
        for (int i = 1; i < rows.Length; i++)
        {
            string[] cells = rows[i].Split(',');
            if (elapsed >= float.Parse(cells[0]))
            {
                interval = float.Parse(cells[1]);
                max = int.Parse(cells[2]);
            }
        }
        // 到时间且没满，生成一只
        if (timer <= 0 && transform.childCount < max)
        {
            timer = interval;
            float angle = Random.Range(0f, 360f);
            Vector3 offset = Quaternion.Euler(0, angle, 0) * Vector3.forward * distance;
            Instantiate(enemyPrefabs[Random.Range(0, enemyPrefabs.Length)], player.position + offset, Quaternion.identity, transform);
        }
    }
}