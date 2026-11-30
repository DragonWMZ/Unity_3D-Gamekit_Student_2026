using UnityEngine;
using FMODUnity;
using FMOD.Studio;
public class EllenAudio : MonoBehaviour
{

    [SerializeField] private CharacterAudio ellenAudioReferences;

    private EventInstance meleeInstance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MeleeAudioPlay(int comboValue, GameObject meleeObj)
    {
        // initialize melee instance with reference to the melee attack reference in ellenAudioReferences
        meleeInstance = RuntimeManager.CreateInstance(ellenAudioReferences.meleeAttack);
        // attaches sound to game object
        RuntimeManager.AttachInstanceToGameObject(meleeInstance, meleeObj);
       // sets parameter and parameter value
       meleeInstance.setParameterByName("ComboValue", comboValue);
       // starts sounds
       meleeInstance.start();
       // releases everything connected to event
       meleeInstance.release();
        // Debug.Log("Combo is: " + comboValue);
    }
}
