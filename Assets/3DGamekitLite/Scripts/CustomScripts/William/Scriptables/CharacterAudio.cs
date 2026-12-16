using UnityEngine;
using FMOD.Studio;
using FMODUnity;
[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/CharacterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Foley Sounds")]
    [SerializeField] public EventReference footstepEvent;

    [SerializeField] private EventReference jumpEvent;
    [SerializeField] private EventReference landEvent;
    
     

    [Header("Attack Sounds")] 
    public EventReference meleeAttackEvent;

    [Header("Damage Sounds")]
    [SerializeField] private EventReference damageEvent;

    [SerializeField] private EventReference deathEvent;
}
