using UnityEngine;

public class BallObject : MonoBehaviour
{

    [SerializeField] private int ballValue;
    [SerializeField] private string currentPocket;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPocket = "99";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public string GetCurrentPocket()
        { return currentPocket; }

    public int GetCurrentValue()
        { return ballValue; }
    public void SetCurrentPocket(string newPocket)
    {
        currentPocket = newPocket;
    }
}
