using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ak;

public class PostWwiseEvent : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] public string _eventName { get; set; }

    private uint stopID;
    private Dictionary<string, uint> playingSounds = new Dictionary<string, uint>();


    public void Play(string eventName)
    {
        _eventName = eventName;
        Play();
    }

    public void Play()
    {
        Stop();
        uint stopID = AkSoundEngine.PostEvent(_eventName, gameObject);
        playingSounds.Add(_eventName, stopID);
    }

    public void Stop()
    {
        Stop(_eventName);
    }
    public void Stop(string eventName)
    {
        playingSounds.TryGetValue(eventName, out stopID);
        playingSounds.Remove(eventName);
        try { AkSoundEngine.StopPlayingID(stopID); }
        catch { }
    }


}
