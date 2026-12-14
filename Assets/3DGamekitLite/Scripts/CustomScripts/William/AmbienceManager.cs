using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public enum AmbienceType
{
    None,
    Outside,
    Inside,
}
public class AmbienceManager : MonoBehaviour
{
    public static AmbienceManager Instance { get; private set; }
    public AmbienceType currentAmbience = AmbienceType.Outside;

    private void Awake()
    {
        //singleton pattern setup. only one instance of this class
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
        DontDestroyOnLoad(this);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayAmbience(AmbienceType ambType)
    {
        currentAmbience = ambType;
        Debug.Log("current ambience:" + currentAmbience);
    }
}
