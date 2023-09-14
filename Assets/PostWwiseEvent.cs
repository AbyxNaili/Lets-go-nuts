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


    public void PlayIfNotPlaying(string eventName)
    {
        if (playingSounds.ContainsKey(eventName))
        {
            return;
        }
        _eventName = eventName;
        PlayAndRemember();
    }

    public void PlayOverride(string eventName)
    {
        _eventName = eventName;
        Stop();
        PlayAndRemember();
    }
    public uint PlayAndForget(string eventName)
    {
        return AkSoundEngine.PostEvent(eventName, gameObject);
    }

    private void PlayAndRemember()
    {
        stopID = PlayAndForget(_eventName);
        playingSounds.Add(_eventName, stopID);
    }

    public void Stop()
    {
        Stop(_eventName);
    }

    public void ShouldPlay(string eventName, bool playOrPause)
    {
        if (playOrPause)
        {
            PlayIfNotPlaying(eventName);
        }
        else
        {
            Stop(eventName);
        }
    }
    public void Stop(string eventName)
    {
        playingSounds.TryGetValue(eventName, out stopID);
        try { 
            AkSoundEngine.StopPlayingID(stopID); 
            playingSounds.Remove(eventName);
        }
        catch {
            print("Stop not possible");
        }
    }


}
