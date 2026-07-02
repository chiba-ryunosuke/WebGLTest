using TMPro;
using UnityEngine;

public class ClickUpgradeCostText : MonoBehaviour
{
    [SerializeField]
    private PlayerDamageUpgrade playerDamageUpgrade;

    [SerializeField]
    private TextMeshProUGUI costText;

    void Update()
    {
        costText.text = $"Cost : {playerDamageUpgrade.UpgradeCost}";
    }
}