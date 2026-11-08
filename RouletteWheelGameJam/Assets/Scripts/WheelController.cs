using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelController : MonoBehaviour
{

    // Plan - Check each ball, each ball will hold the PocketObject of the pocket its currently in, then this script will iterate through the ball list and check if each balls stored pocket number is the same as any of the ones in the bets

    [Header("Wheel Components")]
    [SerializeField] private GameObject wheelSpinner;
    [SerializeField] private GameObject decorativeSpinner;
    [SerializeField] private float spinSpeed;
    [SerializeField] private float maxSpinSpeed;
    [SerializeField] private bool isSpinning;

    [Header("Ball Components")]
    [SerializeField] private List<GameObject> ballList;
    [SerializeField] private GameObject ballInspectorParent;

    // Dont think we actually need these cant lie
    [SerializeField] private GameObject pocketListParent;
    [SerializeField] private List<Transform> pocketList;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
                CalculateTotal();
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

    public void CalculateTotal()
    {
        int totalPayout = 0;
        foreach (GameObject ball in ballList)
        {
            BallObject ballData = ball.GetComponent<BallObject>();

            // If the ball is currently in a pocket, Just in case they fly out somewhere, which they shouldnt be able to, but you can never be too sure
            if(ballData.GetCurrentPocket()!=99)
            {
                // TODO Check the ball against all bets with an IF

                // Add the current value of this ball to the total payout when the ball is on a winning pocket
                totalPayout += ballData.GetCurrentValue();
            }
        }

        // TODO pass total payout out, spin is over, Kaboom
        Debug.Log("Total Payout : " + totalPayout);
        isSpinning = false;
    }
}
