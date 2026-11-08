using UnityEngine;

public class BallObject : MonoBehaviour
{

    [SerializeField] private int ballValue, currentPocket;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPocket = 99;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int GetCurrentPocket()
        { return currentPocket; }

    public int GetCurrentValue()
        { return ballValue; }
    public void SetCurrentPocket(int newPocket)
    {
        currentPocket = newPocket;
    }
}
