using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class EnemyAudio : MonoBehaviour
{
    public CharacterAudio characterAudio;

   private EventInstance gunnerPunch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MeleeAudioPlay(GameObject meleeObj)
    {
        gunnerPunch = RuntimeManager.CreateInstance(characterAudio.meleeAttackEvent);
        RuntimeManager.AttachInstanceToGameObject(gunnerPunch, meleeObj);
        gunnerPunch.start();
        gunnerPunch.release();
    }
}
