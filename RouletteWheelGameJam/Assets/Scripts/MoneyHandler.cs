using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;


public class MoneyHandler : MonoBehaviour
{
    public int quotaAmmount;
    public int Money;
    [SerializeField] TMP_Text MoneyCounter;
    [SerializeField] TMP_Text QuotaUI;
    public int currentSpins;
    [SerializeField] int SpinsTillQuota;
    [SerializeField] GameObject DangerChoices;
    [SerializeField] playerController playerController;
    [SerializeField] GameObject exitSpinButton;
    int Willdie;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        if(Willdie >= 4)
        {
            SceneManager.LoadScene("Dead");
            return;

        }

        QuotaUI.SetText ("Tab: $ " + quotaAmmount.ToString());
        MoneyCounter.SetText ( "$ " + Money.ToString());
        if (currentSpins >= SpinsTillQuota)
        {
            currentSpins -= SpinsTillQuota;

            if (Money >= quotaAmmount)
            {
                Money -= quotaAmmount;
                quotaAmmount *= 2;
            }
            else
            {
                Willdie++;

                exitSpinButton.SetActive(false);
                DangerChoices.SetActive(true);

                Time.timeScale = 0;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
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
       
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
   

}
