using UnityEngine;

public class EllenAudio : MonoBehaviour
{

    [SerializeField] private CharacterAudio ellenAudioReferences;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MeleeAudioPlay(int comboValue)
    {
        Debug.Log("Combo is: " + comboValue);
    }
}
