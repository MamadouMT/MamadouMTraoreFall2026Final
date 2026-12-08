using UnityEngine;

public class MoneyZone : MonoBehaviour
{
    public int moneyPerSecond = 1;

    private Money money;

    void Start()
    {
        money = FindFirstObjectByType<Money>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            InvokeRepeating(nameof(EarnMoney), 1f, 1f);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CancelInvoke(nameof(EarnMoney));
        }
    }

    void EarnMoney()
    {
        if (money != null)
        {
            money.AddMoney(moneyPerSecond);
        }
    }
}