using TMPro;
using UnityEngine;

public class CriticalUpgradeCostText : MonoBehaviour
{
    [SerializeField]
    private CriticalUpgrade criticalUpgrade;

    [SerializeField]
    private TextMeshProUGUI costText;

    void Update()
    {
        costText.text = $"Cost : {criticalUpgrade.UpgradeCost}";
    }
}