using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class DrinkSpawner : MonoBehaviour
{
    public List<GameObject> drinkList;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        drinkList = new List<GameObject>(Resources.LoadAll<GameObject>("Drinks"));
        spawnRandomDrink();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void spawnRandomDrink()
    {
        int randomDrink = Random.Range(0, drinkList.Count - 1);
        Instantiate(drinkList[randomDrink], transform.position, transform.rotation);
    }
}
