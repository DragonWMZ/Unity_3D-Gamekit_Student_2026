using UnityEngine;
using FMOD.Studio;
using FMODUnity;
[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/CharacterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Foley Sounds")]
    [SerializeField] public EventReference footstepEvent;

    [SerializeField] public EventReference jumpEvent;
    [SerializeField] public EventReference landEvent;
    
     

    [Header("Attack Sounds")] 
    public EventReference meleeAttackEvent;

    public EventReference rangedAttackEvent;

    [Header("Damage Sounds")]
    [SerializeField] public EventReference damageEvent;

    [SerializeField] private EventReference deathEvent;
}
