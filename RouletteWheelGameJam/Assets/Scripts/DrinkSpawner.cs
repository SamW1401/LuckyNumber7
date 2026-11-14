using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using static InteractorRayCast;

public class DrinkSpawner : MonoBehaviour
{
    public List<GameObject> drinkList;
    MoneyHandler money;
    AudioManager audioManager;
    List<GameObject> spawnedDrinks = new List<GameObject>();

    private void Awake()
    {
        money = FindAnyObjectByType<MoneyHandler>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    void Start()
    {
        drinkList = new List<GameObject>(Resources.LoadAll<GameObject>("Drinks"));

        SpawnRandomDrink();
    }

    public void SpawnRandomDrink()
    {
        // Destroy all drinks that haven't been bought
        foreach (GameObject drink in spawnedDrinks)
        {
            if (drink != null)
            {
                DrinkController controller = drink.GetComponent<DrinkController>();

                if (controller != null && !controller.isBought)
                {
                    Destroy(drink);
                }
            }
        }

        // Remove destroyed/null references
        spawnedDrinks.RemoveAll(drink => drink == null || !drink.GetComponent<DrinkController>().isBought);

        // Spawn a new random drink
        if (drinkList.Count > 0)
        {
            int randomDrink = Random.Range(0, drinkList.Count);

            GameObject newDrink = Instantiate(drinkList[randomDrink], transform.position, transform.rotation);
            spawnedDrinks.Add(newDrink);
            audioManager.PlaySFX(audioManager.bell);
        }
    }
}
