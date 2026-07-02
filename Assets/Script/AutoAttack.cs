using UnityEngine;

public class AutoAttack : MonoBehaviour
{
    [SerializeField]
    private EnemyStats enemyStats;

    [SerializeField]
    public int damagePerSecond = 1;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            timer -= 1f;
            enemyStats.AutoDamage(damagePerSecond);
        }
    }
}