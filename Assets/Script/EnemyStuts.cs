using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [SerializeField]
    private PlayerStats player;

    [SerializeField]
    private StageManager stageManager;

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
        ApplyDamage(player._damage);
        SEManager.Instance.PlaySE(0);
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