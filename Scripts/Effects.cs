using UnityEngine;

public class Effects : MonoBehaviour
{
    public GameObject hitPrefab;
    public GameObject defeatPrefab;

    // 击退效果
    public void Hit(Vector3 spot)
    {
        Destroy(Instantiate(hitPrefab, spot, Quaternion.identity), 1f);
    }

    // 击败效果
    public void Defeat(Vector3 spot)
    {
        Destroy(Instantiate(defeatPrefab, spot, Quaternion.identity), 1f);
    }
}