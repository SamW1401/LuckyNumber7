using System;
using UnityEngine;

public class PocketObject : MonoBehaviour
{
    [SerializeField] private int pocketNumber;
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
        // Cant set pocket number to null, so just set it to 99 instead
        other.GetComponent<BallObject>().SetCurrentPocket(99);
    }
}
