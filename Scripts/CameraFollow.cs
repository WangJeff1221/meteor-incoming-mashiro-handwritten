using Unity.Cinemachine;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // 镜头，平时和冲刺的范围
    CinemachineCamera cam;
    public float normalSize = 5.8f;
    public float sprintSize = 7f;

    // 找到镜头
    void Start()
    {
        cam = GetComponent<CinemachineCamera>();
    }

    // 镜头平滑地靠过去
    void Update()
    {
        // 冲刺时范围变大
        float targetSize = normalSize;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            targetSize = sprintSize;
        }
        // 平滑拉远、拉近
        cam.Lens.OrthographicSize = Mathf.Lerp(cam.Lens.OrthographicSize, targetSize, 3f * Time.deltaTime);
    }
}