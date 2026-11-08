using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelController : MonoBehaviour
{
    [Header("Wheel Components")]
    [SerializeField] private GameObject wheelSpinner;
    [SerializeField] private GameObject decorativeSpinner;
    [SerializeField] private float spinSpeed;
    [SerializeField] private float maxSpinSpeed;
    [SerializeField] private bool isSpinning;

    [Header("Ball Components")]
    [SerializeField] private List<GameObject> ballList;
    [SerializeField] private GameObject ballInspectorParent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxSpinSpeed = 5;
        AddBallsToList();
        StartTransformSpin();
    }

    // Update is called once per frame
    void Update()
    {
        if(isSpinning)
        {
            if(spinSpeed>=0.001f)
            {
                wheelSpinner.transform.Rotate(new Vector3(0, spinSpeed, 0));
                decorativeSpinner.transform.Rotate(new Vector3(0,-spinSpeed,0));    

                // Spin it down faster if it goes below half speed so it doesnt take 9 years to stop
                if(spinSpeed>=0.45f)
                {
                    spinSpeed *= 0.995f;
                }
                else
                {
                    spinSpeed *= 0.95f;
                }
            }
            else
            {
                isSpinning = false;
                spinSpeed = 0;
            }
        }
    }

    public void StartTransformSpin()
    {
        // Only start it if its not currently spinning
        if (!isSpinning)
        {
            spinSpeed = maxSpinSpeed;
            isSpinning = true;
        }
    }

    // Iterate through the ballInspectorParent for any new balls and add them to the list to be checked for collisions with the wheel.
    // Should be called at the start of every spin, and if any abilities add a ball mid-spin etc to ensure all balls can be handled correctly.
    public void AddBallsToList()
    {
        foreach (Transform newBall in ballInspectorParent.GetComponentsInChildren<Transform>())
        {
            // In case anything ever accidentally gets added to the parent, it wont add them unless they have the correct name, also any special balls will still be added so long as the name contains "RouletteBall"
            if (newBall.name.Contains("RouletteBall"))
            {
                ballList.Add(newBall.gameObject);
            }
        }
    }

    IEnumerator SpinWheelCoroutine()
    {
        wheelSpinner.transform.Rotate(new Vector3(0, spinSpeed, 0));
        spinSpeed *= 0.95f;
        if (spinSpeed <= 0.001)
        {
            yield break;
        }
        yield return new WaitForSeconds(0.1f);
    }
}
