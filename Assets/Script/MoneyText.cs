using TMPro;
using UnityEngine;

public class MoneyText : MonoBehaviour
{
    [SerializeField]
    private MoneyStats _moneyStats;

    [SerializeField]
    private TextMeshProUGUI _moneyText;

    void Update()
    {
        _moneyText.text = $"Money : {_moneyStats.Money}";
    }
}
