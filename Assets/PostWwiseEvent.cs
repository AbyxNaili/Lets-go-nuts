using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ak;

public class PostWwiseEvent : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] public string eventName { get; set; }

    private uint stopID;


    // Update is called once per frame
    public void Play()
    {
        uint stopID = AkSoundEngine.PostEvent(eventName, gameObject);
    }

    public void Stop()
    {
        AkSoundEngine.StopPlayingID(stopID);
    }
}
