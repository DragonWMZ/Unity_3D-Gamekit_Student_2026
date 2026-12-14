using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class AmbienceTrigger : MonoBehaviour
{
   [SerializeField] private AmbienceType enterAmbience;

   private AmbienceManager ambManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       ambManager = AmbienceManager.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ambManager.PlayAmbience(enterAmbience);
        }
    }
}
