using UnityEngine;

public class MoneyStats : MonoBehaviour
{
    private int money = 0;

    public int Money => money;

    public void AddMoney(int amount)
    {
        money += amount;
    }

    public bool UseMoney(int amount)
    {
        if (money < amount)
        {
            return false;
        }

        money -= amount;
        return true;
    }
}