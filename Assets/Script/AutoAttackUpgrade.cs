using UnityEngine;

public class AutoAttackUpgrade : MonoBehaviour
{
    [SerializeField]
    private MoneyStats moneyStats;

    [SerializeField]
    private AutoAttack autoAttack;

    [SerializeField]
    private int upgradeCost = 10;

    public int UpgradeCost => upgradeCost;
    [SerializeField]
    private int increaseDamage = 1;

    public void UpgradeDamage()
    {
        if (moneyStats.UseMoney(upgradeCost))
        {
            autoAttack.damagePerSecond += increaseDamage;
            upgradeCost = Mathf.FloorToInt(upgradeCost * 1.5f);
            Debug.Log("DPSアップ！");
        }
        else
        {
            Debug.Log("お金が足りません");
        }
    }
}