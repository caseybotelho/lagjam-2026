using System;
using UnityEngine;
using UnityEngine.Playables;

public class ActOneCinematicDirector : MonoBehaviour
{
    [SerializeField] private PlayableDirector OnClickProfCine1;

    void Start()
    {
        SubscribeToStoryEvents();
    }

    private void SubscribeToStoryEvents()
    {
        //professor
        InteractableProfessor.OnClickProfCine1 += PlayProfCine1;
    }
    

    // Professor
    private void PlayProfCine1()
    {
        OnClickProfCine1.Play();
        InteractableProfessor.OnClickProfCine1 -= PlayProfCine1;
    }

}
