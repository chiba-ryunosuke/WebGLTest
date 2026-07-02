using UnityEngine;

public class PlayerDamageUpgrade : MonoBehaviour
{
    [SerializeField]
    private MoneyStats moneyStats;

    [SerializeField]
    private PlayerStats playerStats;

    [SerializeField]
    private int upgradeCost = 10;

    public int UpgradeCost => upgradeCost;
    [SerializeField]
    private int increaseDamage = 1;

    public void UpgradeDamage()
    {
        if (moneyStats.UseMoney(upgradeCost))
        {
            playerStats._damage += increaseDamage;
            upgradeCost = Mathf.FloorToInt(upgradeCost * 1.5f);
            Debug.Log("ダメージアップ！");
        }
        else
        {
            Debug.Log("お金が足りません");
        }
    }
}