using UnityEngine;
public class PlayerController : MonoBehaviour
{
    // 移动组件
    CharacterController controller;
    // 走路和冲刺速度
    public float speed = 5.5f;
    public float sprintSpeed = 8.5f;
    
    // 动画组件
    Animator animator;
    // 找到组件
     void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }
    // 移动、转身、动作
    void Update()
    {
        // 读取按键，算出方向
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(moveX,0,moveZ);
        // 冲刺
        float currentSpeed = speed;
        if(Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed = sprintSpeed;
        }
        // 移动
        controller.Move(direction * currentSpeed * Time.deltaTime);
        // 转身
        if(direction != Vector3.zero)
        {
            transform.forward = direction;
        }
        // 切换站、走、跑动画
        animator.SetFloat("Speed",direction.magnitude * currentSpeed );
    }
}
