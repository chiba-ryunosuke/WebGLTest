using TMPro;
using UnityEngine;

public class EnemyHpText : MonoBehaviour
{
    [SerializeField]
    private EnemyStats _enemyStats;

    [SerializeField]
    private TextMeshProUGUI _hpText;

    void Update()
    {
        _hpText.text = $"HP : {_enemyStats._hp}/{_enemyStats._maxHp}";
    }
}