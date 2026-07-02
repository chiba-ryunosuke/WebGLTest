using UnityEngine;

public class StageManager : MonoBehaviour
{
    [SerializeField]
    private int _stage = 1;

    [SerializeField]
    private int _baseHp = 10;

    [SerializeField]
    private int _baseReward = 10;

    [SerializeField]
    private MoneyStats moneyStats;
    public int GetEnemyHp()
    {
        return Mathf.FloorToInt(_baseHp * Mathf.Pow(1.2f, _stage - 1));
    }
    public int GetReward()
    {
        return Mathf.FloorToInt(_baseReward * Mathf.Pow(1.15f, _stage - 1));
    }

    public void NextStage()
    {
        int reward = GetReward();

        moneyStats.AddMoney(reward);

        Debug.Log($"Stage {_stage} Clear!");
        Debug.Log($"Reward : {reward}");

        _stage++;
    }
}