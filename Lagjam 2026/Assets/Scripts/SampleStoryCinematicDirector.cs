using System;
using UnityEngine;
using UnityEngine.Playables;

public class SampleStoryCinematicDirector : MonoBehaviour
{
    [SerializeField]
    private PlayableDirector summonCinematic;

    void Start()
    {
        SubscribeToStoryEvents();
    }

    private void SubscribeToStoryEvents()
    {
        InteractablePuppet.OnClickPuppetSummonsThing += PlaySummonCinematic;
    }
    
    private void PlaySummonCinematic()
    {
        summonCinematic.Play();
        InteractablePuppet.OnClickPuppetSummonsThing -= PlaySummonCinematic;
    }
}
