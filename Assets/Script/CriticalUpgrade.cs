using UnityEngine;

public class CriticalUpgrade : MonoBehaviour
{
    [SerializeField]
    private MoneyStats moneyStats;

    [SerializeField]
    private EnemyStats enemyStats;

    [SerializeField]
    private int upgradeCost = 20;

    public int UpgradeCost => upgradeCost;

    [SerializeField]
    private float increaseRate = 1f; // 1%アップ

    public void UpgradeCritical()
    {
        if (moneyStats.UseMoney(upgradeCost))
        {
            enemyStats.AddCriticalRate(increaseRate);

            upgradeCost = Mathf.FloorToInt(upgradeCost * 1.5f);

            Debug.Log($"クリティカル率：{enemyStats.CriticalRate}%");
        }
        else
        {
            Debug.Log("お金が足りません");
        }
    }
}