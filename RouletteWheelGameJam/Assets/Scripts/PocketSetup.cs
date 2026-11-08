using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PocketSetup : MonoBehaviour
{

    [SerializeField] private List<Transform> pocketList = new List<Transform>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get each of the pocket game objects
        foreach (Transform pocket in this.gameObject.GetComponentsInChildren<Transform>()) 
        { 
            if(pocket != this.gameObject.transform)
            {
                pocketList.Add(pocket.GetComponent<Transform>());
            }
        }
        ResetPockets();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ResetPockets()
    {
        float rotationAmount = 0;
        foreach (Transform pocket in pocketList)
        {   
            pocket.transform.RotateAround(this.transform.position,transform.up,rotationAmount);
            rotationAmount += 9.7297f;
        }
    }

}
