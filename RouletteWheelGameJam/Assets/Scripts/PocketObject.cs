using System;
using UnityEngine;

public class PocketObject : MonoBehaviour
{
    [SerializeField] private string pocketNumber;
    [SerializeField] private string pocketColour;

    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.name.Contains("RouletteBall"))
        {
            other.GetComponent<BallObject>().SetCurrentPocket(pocketNumber);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        other.GetComponent<BallObject>().SetCurrentPocket(null);
    }

    public string GetColour()
    {
        return pocketColour;
    }

    public string GetPocketNumber()
    { 
        return pocketNumber;
    }
}
