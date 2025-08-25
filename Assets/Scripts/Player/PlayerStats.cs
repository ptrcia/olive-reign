using UnityEngine;
public class PlayerStats : MonoBehaviour
{
    int stepsLeft = 20;
    int moneyLeft = 100;
    int roomsVisited = 0;

    private void Start()
    {
        UIManager.Instance.UpdatePlayerStats(stepsLeft, moneyLeft, roomsVisited);
    }

    public void UseStep()
    {
        if (stepsLeft > 0)
        {
            stepsLeft--;
            UIManager.Instance.UpdatePlayerStats(stepsLeft, moneyLeft, roomsVisited);
        }
        else
        {
            Debug.Log("No steps left!");
        }
    }

    public void SpendMoney(int amount)
    {
        if (moneyLeft >= amount)
        {
            moneyLeft -= amount;
            UIManager.Instance.UpdatePlayerStats(stepsLeft, moneyLeft, roomsVisited);
        }
        else
        {
            Debug.Log("Not enough money!");
        }
    }

    public void VisitRoom()
    {
        roomsVisited++;
        UIManager.Instance.UpdatePlayerStats(stepsLeft, moneyLeft, roomsVisited);
    }
}