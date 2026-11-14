using UnityEngine;
using UnityEngine.Events;
public class DrinkController : MonoBehaviour
{
    public bool isBought = false;

    [SerializeField] int price = 5;

    InteractableObj interactable;
    MoneyHandler money;
    AudioManager audioManager;
    [SerializeField] UnityEvent ThisWillHappenOnDrink;

    private void Awake()
    {
        interactable = GetComponent<InteractableObj>();
        money = FindAnyObjectByType<MoneyHandler>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    public void BuyDrink()
    {
        if (isBought == false && money.Money >= price)
        {
            isBought = true;
            money.TakeCost(price);
            audioManager.PlaySFX(audioManager.buy);
        }
        else if (isBought == true)
        {
            ThisWillHappenOnDrink.Invoke();
            Destroy(gameObject);
            interactable.Cannotuse();
            audioManager.PlaySFX(audioManager.drink);
        }
    }
}