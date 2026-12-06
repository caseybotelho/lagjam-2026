using System;
using UnityEngine;
using UnityEngine.Playables;

public class ActOneCinematicDirector : MonoBehaviour
{
    [SerializeField] private PlayableDirector OnClickProfCine1;
    [SerializeField] private PlayableDirector OnClickDetectCine1;
    [SerializeField] private PlayableDirector OnClickBloodCine1;
    [SerializeField] private PlayableDirector OnClickScriptCine1;
    [SerializeField] private PlayableDirector OnClickPosterCine1;
    [SerializeField] private PlayableDirector OnClickPuntherCine1;
    [SerializeField] private PlayableDirector OnClickLimaCine1;
    [SerializeField] private PlayableDirector OnClickLimaCine2;
    [SerializeField] private PlayableDirector OnClickLimaCine3;
    [SerializeField] private PlayableDirector OnClickPapaCine1;
    [SerializeField] private PlayableDirector OnClickBlueCine1;
    [SerializeField] private PlayableDirector OnClickBlueCine2;
    [SerializeField] private PlayableDirector OnClickRoyalCine1;
    [SerializeField] private PlayableDirector OnClickVenessaCine1;
    [SerializeField] private PlayableDirector OnClickCatwalkCine1;

    void Start()
    {
        SubscribeToStoryEvents();
    }

    private void SubscribeToStoryEvents()
    {
        //CHARACTERS

        //professor
        InteractableProfessor.OnClickProfCine1 += PlayProfCine1;

        //limabear
        InteractableLimabear.OnClickLimaCine1 += PlayLimaCine1;
        InteractableLimabear.OnClickLimaCine2 += PlayLimaCine2;
        InteractableLimabear.OnClickLimaCine3 += PlayLimaCine3;

        //papa
        InteractablePapa.OnClickPapaCine1 += PlayPapaCine1;

        //blueberry
        InteractableBlueberry.OnClickBlueCine1 += PlayBlueCine1;
        InteractableBlueberry.OnClickBlueCine2 += PlayBlueCine2;

        //royal
        InteractableRoyal.OnClickRoyalCine1 += PlayRoyalCine1;

        //venessa
        InteractableVenessa.OnClickVenessaCine1 += PlayVenessaCine1;


        //OBJECTS

        //detective
        InteractableDetective.OnClickDetectCine1 += PlayDetectCine1;
        //bloody sword
        InteractableBloodySword.OnClickBloodCine1 += PlayBloodCine1;
        //script
        InteractableScript.OnClickScriptCine1 += PlayScriptCine1;
        //poster
        InteractablePlayPoster.OnClickPosterCine1 += PlayPosterCine1;
        //punther
        InteractablePunther.OnClickPuntherCine1 += PlayPuntherCine1;
        //catwalk
        InteractableCatwalk.OnClickCatwalkCine1 += PlayCatwalkCine1;
    }
    

    //CHARACTERS

    // Professor
    private void PlayProfCine1()
    {
        OnClickProfCine1.Play();
        InteractableProfessor.OnClickProfCine1 -= PlayProfCine1;
    }

    // Limabear
    private void PlayLimaCine1()
    {
        OnClickLimaCine1.Play();
        InteractableLimabear.OnClickLimaCine1 -= PlayLimaCine1;
    }

    private void PlayLimaCine2()
    {
        OnClickLimaCine2.Play();
        InteractableLimabear.OnClickLimaCine2 -= PlayLimaCine2;
    }

    private void PlayLimaCine3()
    {
        OnClickLimaCine3.Play();
        InteractableLimabear.OnClickLimaCine3 -= PlayLimaCine3;
    }

    // Papa
    private void PlayPapaCine1()
    {
        OnClickPapaCine1.Play();
        //InteractablePapa.OnClickPapaCine1 -= PlayPapaCine1;
    }

    // Blueberry
    private void PlayBlueCine1()
    {
        OnClickBlueCine1.Play();
        InteractableBlueberry.OnClickBlueCine1 -= PlayBlueCine1;
    }

    // Blueberry
    private void PlayBlueCine2()
    {
        OnClickBlueCine2.Play();
        InteractableBlueberry.OnClickBlueCine2 -= PlayBlueCine2;
    }

    // Royal
    private void PlayRoyalCine1()
    {
        OnClickRoyalCine1.Play();
        InteractableRoyal.OnClickRoyalCine1 -= PlayRoyalCine1;
    }

    // Venessa
    private void PlayVenessaCine1()
    {
        OnClickVenessaCine1.Play();
        InteractableVenessa.OnClickVenessaCine1 -= PlayVenessaCine1;
    }

    //OBJECTS

    //Detective
    private void PlayDetectCine1()
    {
        OnClickDetectCine1.Play();
        InteractableDetective.OnClickDetectCine1 -= PlayDetectCine1;
    }

    //Bloody Sword
    private void PlayBloodCine1()
    {
        OnClickBloodCine1.Play();
        InteractableBloodySword.OnClickBloodCine1 -= PlayBloodCine1;
    }

    //Script
    private void PlayScriptCine1()
    {
        OnClickScriptCine1.Play();
        InteractableScript.OnClickScriptCine1 -= PlayScriptCine1;
    }
    //Poster
    private void PlayPosterCine1()
    {
        OnClickPosterCine1.Play();
        InteractablePlayPoster.OnClickPosterCine1 -= PlayPosterCine1;
    }
    //Punther
    private void PlayPuntherCine1()
    {
        OnClickPuntherCine1.Play();
        InteractablePunther.OnClickPuntherCine1 -= PlayPuntherCine1;
    }
    //Catwalk
    private void PlayCatwalkCine1()
    {
        OnClickCatwalkCine1.Play();
        InteractableCatwalk.OnClickCatwalkCine1 -= PlayCatwalkCine1;
    }
}
