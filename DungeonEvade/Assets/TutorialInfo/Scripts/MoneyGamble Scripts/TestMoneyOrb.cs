
using UnityEngine;

public class TestMoneyOrb : MonoBehaviour
{
    public int moneyAmount = 100000;

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            MoneyManager moneyManager =
                FindObjectOfType<MoneyManager>();

            if (moneyManager != null)
            {
                moneyManager.AddMoney(
                    moneyAmount,
                    "Test Money Orb"
                );

                collected = true;
                Destroy(gameObject);
            }
        }
    }
}
