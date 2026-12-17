using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class EnemyAudio : MonoBehaviour
{
    public CharacterAudio characterAudio;

   private EventInstance gunnerPunch;

   private EventInstance gunnerGrenadeExplode;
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

    public void GrenadeExplodeAudioPlay(GameObject grenadeObj)
    {
        gunnerGrenadeExplode = RuntimeManager.CreateInstance(characterAudio.rangedAttackEvent);
        RuntimeManager.AttachInstanceToGameObject(gunnerGrenadeExplode, grenadeObj);
        gunnerGrenadeExplode.start();
        gunnerGrenadeExplode.release();
    }
}
