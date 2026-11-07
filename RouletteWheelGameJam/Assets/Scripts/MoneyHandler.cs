using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;


public class MoneyHandler : MonoBehaviour
{
    public int quotaAmmount;
    public int Money;
    [SerializeField] TMP_Text MoneyCounter;
    [SerializeField] TMP_Text QuotaUI;
   [SerializeField] int currentSpins;
    [SerializeField] int SpinsTillQuota;
    [SerializeField] GameObject DangerChoices;
    [SerializeField] playerController playerController;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {

        QuotaUI.SetText ("Tab: $ " + quotaAmmount.ToString());
        MoneyCounter.SetText ( "$ " + Money.ToString());
        if(currentSpins>= SpinsTillQuota)
        {
            if(Money>= quotaAmmount)
            {
                currentSpins -= SpinsTillQuota;
                Money -= quotaAmmount;
                quotaAmmount *= 2;
            }
            if (Money < quotaAmmount) 
            { 
                currentSpins -= SpinsTillQuota;
                DangerChoices.SetActive (true);
                Time.timeScale = 0;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                playerController.enabled = false;
            }
        }
        
    }
    public void TakeCost(int Cost)
    {
        Money -= Cost;
    }
    public void GiveMoney(int ammount)
    {
        Money += ammount;
    }
    public void Unpause()
    {
        playerController.enabled = true;
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
