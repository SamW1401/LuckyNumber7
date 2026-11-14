using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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

    [SerializeField] private bool canSpin = true;

    [Header("Ball Components")]
    [SerializeField] private List<GameObject> ballList;
    [SerializeField] private GameObject ballInspectorParent;

    [SerializeField] private betCounter bettingDictionary;

    [SerializeField] private int betPayoutModifier;

    // Dont think we actually need these cant lie
    [SerializeField] private GameObject pocketListParent;
    [SerializeField] private List<Transform> pocketList;
    [Header("EthanBit")]
    [SerializeField] private MoneyHandler moneyHandler;
    [SerializeField] GameObject SpinButton;
    [SerializeField] GameObject Ballprefab;

    AudioManager audioManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canSpin = true;
        AddBallsToList();
        AddPocketsToList();
        isSpinning = false;

        audioManager = FindAnyObjectByType<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (canSpin)
        {
            SpinButton.SetActive(true);
        }
        if (!canSpin)
        {
            SpinButton.SetActive(false);
        }
        if (isSpinning)
        {
            if (spinSpeed >= 0.001f)
            {
                wheelSpinner.transform.Rotate(new Vector3(0, spinSpeed, 0));
                decorativeSpinner.transform.Rotate(new Vector3(0, -spinSpeed, 0));

                // Spin it down faster if it goes below half speed so it doesnt take 9 years to stop
                if (spinSpeed >= 0.45f)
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
                spinSpeed = 0;
                isSpinning = false;
                StartCoroutine(WaitSec(3));

            }
        }
    }

    public void StartTransformSpin()
    {
        // Only start it if its not currently spinning
        if (!isSpinning&&canSpin)
        {
            ResetBalls();
            spinSpeed = maxSpinSpeed;
            isSpinning = true;
            canSpin = false;
            audioManager.PlaySFX(audioManager.spin);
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

    public void AddPocketsToList()
    {
        foreach (Transform newPocket in pocketListParent.GetComponentsInChildren<Transform>())
        {
            if(newPocket.name!="Pocket Parent")
            {
                pocketList.Add(newPocket);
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
            if (ballData.GetCurrentPocket() != null)
            {
                // Flip through the dictionary of bets, and check the bet Key ( The number / Group ) to see if it matches the pocket, if it does, then add betPayoutModifier*Value to the total Payout
                foreach (KeyValuePair<string, int> bet in bettingDictionary.bets)
                {
                    // If the Key is a single pocket, it works here
                    if (bet.Key == ballData.GetCurrentPocket())
                    {
                        totalPayout += bet.Value * betPayoutModifier;
                    }

                    // Otherwise we need to flick through all the groupings
                    else
                    {
                        int intBallPocketNumber = int.Parse(ballData.GetCurrentPocket());

                        if (bet.Key == "1st 12")
                        {
                            // Convert the balls current pocket to an int
                            if (intBallPocketNumber <= 12)
                            {
                                totalPayout += (bet.Value * betPayoutModifier);
                            }
                        }
                        if (bet.Key == "2nd 12")
                        {
                            if (intBallPocketNumber > 12 && intBallPocketNumber <= 24)
                            {
                                totalPayout += (bet.Value * betPayoutModifier);
                            }
                        }
                        if (bet.Key == "3rd 12")
                        {
                            if (intBallPocketNumber > 24 && intBallPocketNumber <= 36)
                            {
                                totalPayout += (bet.Value * betPayoutModifier);
                            }
                        }
                        if (bet.Key == "1 to 18")
                        {
                            if (intBallPocketNumber >= 1 && intBallPocketNumber <= 18)
                            {
                                totalPayout += (bet.Value * betPayoutModifier);
                            }
                        }
                        if (bet.Key == "19 to 36")
                        {
                            if (intBallPocketNumber >= 19 && intBallPocketNumber <= 36)
                            {
                                totalPayout += (bet.Value * betPayoutModifier);
                            }
                        }
                        if (bet.Key == "Even")
                        {
                            if (intBallPocketNumber % 2 == 0)
                            {
                                totalPayout += (bet.Value * betPayoutModifier);
                            }
                        }
                        if (bet.Key == "Odd")
                        {
                            if (intBallPocketNumber % 2 == 1)
                            {
                                totalPayout += (bet.Value * betPayoutModifier);
                            }
                        }

                        // Colours are a lil more compplex, we need to check through the the pocket list for whatever pocket the ball is in, then compare its colour to the bet
                        if (bet.Key == "Red")
                        {
                            foreach (Transform pocket in pocketList)
                            {
                                // If the pocket we are on matches the pocket the ball is on
                                if (pocket.gameObject.GetComponent<PocketObject>().GetPocketNumber() == ballData.GetCurrentPocket())
                                {
                                    // Check if the colour of the pocket matches the bet
                                    if (pocket.gameObject.GetComponent<PocketObject>().GetColour() == "Red")
                                    {
                                        totalPayout += (bet.Value * betPayoutModifier);
                                    }
                                }
                            }
                        }

                        if (bet.Key == "Black")
                        {
                            foreach (Transform pocket in pocketList)
                            {
                                // If the pocket we are on matches the pocket the ball is on
                                if (pocket.gameObject.GetComponent<PocketObject>().GetPocketNumber() == ballData.GetCurrentPocket())
                                {
                                    // Check if the colour of the pocket matches the bet
                                    if (pocket.gameObject.GetComponent<PocketObject>().GetColour() == "Black")
                                    {
                                        totalPayout += (bet.Value * betPayoutModifier);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }



        // !!!!!!!!!!! ETHAN BIT HERE MONEY THINGS AND STUFF !!!!!!!!!!!!!
        // TODO pass total payout out, spin is over, Kaboom
        Debug.Log("Total Payout : " + totalPayout);
        moneyHandler.GiveMoney(totalPayout);
        // !!!!!!!!!!! ETHAN BIT HERE MONEY THINGS AND STUFF !!!!!!!!!!!!!

        bettingDictionary.clearBets();
        isSpinning = false;
        canSpin = true;
    }



    public void ResetBalls()
    {
        foreach (GameObject ball in ballList)
        {
            // Put em all back in the centre
            ball.transform.localPosition = new Vector3(0,0,0);
        }
    }
    public void makenewball()
    {
        Instantiate(Ballprefab,ballInspectorParent.transform); 
       
    }

    IEnumerator WaitSec(int timeWait)
    {
        yield return new WaitForSeconds(timeWait);
        CalculateTotal();
    }
}
