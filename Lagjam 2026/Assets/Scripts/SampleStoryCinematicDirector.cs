using System;
using UnityEngine;
using UnityEngine.Playables;

public class SampleStoryCinematicDirector : MonoBehaviour
{
    [SerializeField] private PlayableDirector summonCinematic;
    [SerializeField] private PlayableDirector OnClickGreenCine1;
    [SerializeField] private PlayableDirector OnClickGreenCine2;

    void Start()
    {
        SubscribeToStoryEvents();
    }

    private void SubscribeToStoryEvents()
    {
        //puppet
        InteractablePuppet.OnClickPuppetSummonsThing += PlaySummonCinematic;
        //green
        InteractableGreen.OnClickGreenCine1 += PlayGreenCine1;
        InteractableGreen.OnClickGreenCine2 += PlayGreenCine2;
    }
    
    //Puppet
    private void PlaySummonCinematic()
    {
        summonCinematic.Play();
        InteractablePuppet.OnClickPuppetSummonsThing -= PlaySummonCinematic;
    }

    // Green
    private void PlayGreenCine1()
    {
        OnClickGreenCine1.Play();
        InteractableGreen.OnClickGreenCine1 -= PlayGreenCine1;
    }

    private void PlayGreenCine2()
    {
        OnClickGreenCine2.Play();
        InteractableGreen.OnClickGreenCine2 -= PlayGreenCine2;
    }
}
