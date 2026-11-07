using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class disabilitys : MonoBehaviour
{
    [SerializeField] bool leftEyeBlind = false;
    [SerializeField]GameObject lefteyePatch;
    [SerializeField] bool missingLeg = false;
    public playerController playercontroller;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if(leftEyeBlind)
            lefteyePatch.SetActive(true);
        else lefteyePatch.SetActive(false);
        if (missingLeg)
            playercontroller.chopLeg();
        else
            playercontroller.giveLeg();

    }
    public void eye() 
    {
        leftEyeBlind = true;
    }
    public void hand() { }
    public void leg()
    {
        missingLeg = true;
    }
}
