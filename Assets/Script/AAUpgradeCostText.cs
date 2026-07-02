using TMPro;
using UnityEngine;

public class AAUpgradeCostText : MonoBehaviour
{
    [SerializeField]
    private AutoAttackUpgrade autoAttackUpgrade;

    [SerializeField]
    private TextMeshProUGUI costText;

    void Update()
    {
        costText.text = $"Cost : {autoAttackUpgrade.UpgradeCost}";
    }
}