using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ak;

public class PostWwiseEvent : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] public string _eventName { get; set; }

    private uint stopID;


    public void Play(string eventName)
    {
        _eventName = eventName;
        Play();
    }

    public void Play()
    {
        uint stopID = AkSoundEngine.PostEvent(_eventName, gameObject);
    }

    public void Stop()
    {
        AkSoundEngine.StopPlayingID(stopID);
    }
}
