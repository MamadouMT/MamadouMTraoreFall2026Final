using UnityEngine;

public class MinerButton : MonoBehaviour
{
    public GameObject minerPrefab;
    public Transform spawnPoint;

    public int cost = 50;
    public int minerIncome = 5;
    public float minerSpeed = 3f;

    private bool purchased = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !purchased)
        {
            Money money = FindFirstObjectByType<Money>();

            if (money != null)
            {
                if (money.SpendMoney(cost))
                {
                    GameObject newMiner = Instantiate(minerPrefab, spawnPoint.position, spawnPoint.rotation);

                    Miner miner = newMiner.GetComponent<Miner>();
                    miner.moneyPerMine = minerIncome;
                    miner.miningTime = minerSpeed;

                    purchased = true;
                    gameObject.SetActive(false);

                    Debug.Log("Miner purchased!");
                }
                else
                {
                    Debug.Log("Not enough money!");
                }
            }
        }
    }
}