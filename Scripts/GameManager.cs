using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // 剩余时间
    public float remaining = 180f;
    // 界面
    public TMP_Text timerText;
    public GameObject resultPanel;
    public TMP_Text resultTitle;
    // 真白和米歇尔
    public Transform mashiro;
    public Transform michelle;
    bool finished;
    // 开始面板、警告、大陨石
    public GameObject menuPanel;
    public GameObject finalWarning;
    public GameObject finalMeteor;
    // 开场先暂停
    void Start()
    {
        menuPanel.SetActive(true);
       Time.timeScale = 0f;
    }

    // 开始游戏
    public void StartGame()
    {
        menuPanel.SetActive(false);
       Time.timeScale = 1f;
    }
    // 每帧倒计时
    void Update()
    {
        if (finished) return;
        // 倒计时
        remaining -= Time.deltaTime;
        int seconds = Mathf.CeilToInt(remaining);
        timerText.text = seconds / 60 + ":" + (seconds % 60).ToString("00");
        // 最后的警告和大陨石
        if (remaining <= 30) finalWarning.SetActive(true);
        if (remaining <= 10) finalMeteor.SetActive(true);
        if (remaining <= 2.5f) michelle.GetComponentInChildren<Animator>().SetBool("Shield", true);
        // 时间到，判断输赢
        if (remaining <= 0)
        {
            if (Vector3.Distance(mashiro.position, michelle.position) <= 3.1f)
            {
                Finish("Safe at camp!");
            }
            else
            {
                Finish("Caught outside");
            }
        }
    }

    // 显示结果，暂停
    public void Finish(string message)
    {
        finished = true;
        resultPanel.SetActive(true);
        resultTitle.text = message;
        Time.timeScale = 0f;
    }

    // 重新开始
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main");
    }
}