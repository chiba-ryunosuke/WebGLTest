using TMPro;
using UnityEngine;

public class ClickText : MonoBehaviour
{
    [SerializeField]
    private PlayerStats playerStats;

    [SerializeField]
    private TextMeshProUGUI clickDamageText;

    void Update()
    {
        clickDamageText.text = $"Click Damage : {playerStats._damage}";
    }
}