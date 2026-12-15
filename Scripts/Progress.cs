using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Progress : MonoBehaviour
{
    // 经验和等级
    public int xp;
    public int level = 1;
    public int xpNeeded = 3;
    // 界面
    public Image xpFill;
    public TMP_Text levelText;
    public TMP_Text xpText;
    public GameObject upgradePanel;
    // 攻击脚本和营地等级
    public PlayerAttack attack;
    public GameObject[] campLevels;

    // 开场刷新界面
    void Start()
    {
        Refresh();
    }

    // 得到经验，满了就升级
    public void AddXp(int amount)
    {
        xp += amount;
        if (xp >= xpNeeded)
        {
            xp -= xpNeeded;
            level++;
            xpNeeded += 2;
            upgradePanel.SetActive(true);
            Time.timeScale = 0f;
        }
        Refresh();
    }

    // 更新界面
    void Refresh()
    {
        xpFill.fillAmount = (float)xp / xpNeeded;
        levelText.text = "Level " + level;
        xpText.text = "XP " + xp + "/" + xpNeeded;
    }

    // 三个升级选项
    public void ChooseRoar()
    {
        attack.roarRadius += 0.8f;
        Close();
    }

    public void ChooseBite()
    {
        attack.biteRadius += 0.5f;
        Close();
    }

    public void ChooseWind()
    {
        attack.recover += 4f;
        Close();
    }

    // 关掉选择面板
    void Close()
    {
        upgradePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    // 营地升级
    public void CampUpgrade(int rescued)
    {
        for (int i = 0; i < campLevels.Length; i++)
        {
            campLevels[i].SetActive(rescued >= (i + 1) * 2);
        }
    }
}