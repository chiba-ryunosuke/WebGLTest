using TMPro;
using UnityEngine;

public class AAText : MonoBehaviour
{
    [SerializeField]
    private AutoAttack autoAttack;

    [SerializeField]
    private TextMeshProUGUI damageText;

    void Update()
    {
        damageText.text = $"DPS : {autoAttack.damagePerSecond}";
    }
}