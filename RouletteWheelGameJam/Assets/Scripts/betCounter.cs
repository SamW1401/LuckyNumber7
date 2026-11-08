using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class betCounter : MonoBehaviour
{
    [SerializeField] TMP_Text MultiplyerCounter;
    [SerializeField] TMP_Text Betcount;
    int ammountToBet =0;
    int Multiplyer = 1;
    public MoneyHandler MoneyHandler;
   [SerializeField] int currentMoney;

    [SerializeField] WheelController wheelController;

    public Dictionary<string, int> bets = new Dictionary<string, int>();
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Betcount.SetText("Bet: $ "+ammountToBet.ToString());
        MultiplyerCounter.SetText(Multiplyer.ToString()+"x");
        if(Multiplyer<= 0)
        {
            Multiplyer = 1;
        }
        currentMoney = MoneyHandler.Money;
        if (ammountToBet > currentMoney)
        {
            ammountToBet = currentMoney;
        }
        if (ammountToBet <= 0)
        {
            ammountToBet = 1;
        }
    }
    public void increaseBet()
    {
        ammountToBet += (1*Multiplyer);
    }
    public void decreaseBet()
    {
        ammountToBet -= (1 * Multiplyer);
    }
    public void multiplyerUPBig()
    {

        Multiplyer+=10;
    
    }
    public void multiplyerDOWNBig()
    {
        Multiplyer-=10;


    }
    public void multiplyerDOWNSMALL()
    {
        Multiplyer --;


    }
    public void multiplyerUPSMALL()
    {

        Multiplyer ++;

    }
    public void BetButtonPressed(string name)
    {

        if (bets.ContainsKey(name))
        {
            bets[name] += ammountToBet;
        }
        else
        {
            bets.Add(name, ammountToBet);
        }
        MoneyHandler.TakeCost(ammountToBet);
        foreach (KeyValuePair<string, int> bet in bets)
        {
            Debug.Log("Bet: " + bet.Key + " Amount: $" + bet.Value);
        }

    }
    public void clearBets()
    {
        bets.Clear();
    }
    public void SpinThewheel() 
    {

        MoneyHandler.currentSpins++;
        wheelController.StartTransformSpin();

    }
}
