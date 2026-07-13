using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [SerializeField]
    private PlayerStats player;

    [SerializeField]
    private StageManager stageManager;

    [SerializeField]
    private float criticalRate = 10f;

    public float CriticalRate => criticalRate;

    public void AddCriticalRate(float amount)
    {
        criticalRate += amount;

        // 最大100%までにする場合
        criticalRate = Mathf.Clamp(criticalRate, 0f, 100f);
    }

    public int _hp;
    public int _maxHp;
    public int Hp => _hp;
    public int MaxHp => _maxHp;
    void Start()
    {
        _hp = stageManager.GetEnemyHp();
        _maxHp = _hp;
    }

    public void ClickDamage()
    {
        int damage = player._damage;

        // クリティカル判定
        if (Random.Range(0f, 100f) < criticalRate)
        {
            damage *= 2;
            Debug.Log("Critical!");

            SEManager.Instance.PlaySE(1); // クリティカルSE
        }
        else
        {
            SEManager.Instance.PlaySE(0); // 通常SE
        }

        ApplyDamage(damage);
    }

    public void AutoDamage(int damage)
    {
        ApplyDamage(damage);
    }

    private void ApplyDamage(int damage)
    {
        _hp -= damage;

        if (_hp <= 0)
        {
            stageManager.NextStage();
            ResetHp();
        }

        Debug.Log($"HP : {_hp}");
    }
    public void ResetHp()
    {
        _hp = stageManager.GetEnemyHp();
        _maxHp = _hp;
    }
}