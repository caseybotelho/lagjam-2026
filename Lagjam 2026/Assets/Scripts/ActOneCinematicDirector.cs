using System;
using UnityEngine;
using UnityEngine.Playables;

public class ActOneCinematicDirector : MonoBehaviour
{
    [SerializeField]
    private PlayableDirector ProfessorCine;
    [SerializeField]
    private PlayableDirector LimabearCine;

    void Start()
    {
        SubscribeToStoryEvents();
    }

    private void SubscribeToStoryEvents()
    {
        InteractableProfessor.OnClickProfCine1 += PlayProfCine1;
        //InteractableLimabear.OnClickLimaCine1 += PlayLimaCine1;
    }
    
    private void PlayProfCine1()
    {
        ProfessorCine.Play();
        InteractableProfessor.OnClickProfCine1 -= PlayProfCine1;
    }
    
    private void PlayLimaCine1()
    {
        //LimaCine.Play();
        //InteractableLimabear.OnClickLimaCine1 -= PlayLimaCine1;
    }
}
