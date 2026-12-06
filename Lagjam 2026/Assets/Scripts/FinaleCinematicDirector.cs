using System;
using UnityEngine;
using UnityEngine.Playables;

public class FinaleCinematicDirector : MonoBehaviour
{
    [SerializeField] private PlayableDirector OnClickProfFinCine1;
    [SerializeField] private PlayableDirector OnClickPuntherFinCine1;
    [SerializeField] private PlayableDirector OnClickLimaFinCine1;
    [SerializeField] private PlayableDirector OnClickPapaFinCine1;
    [SerializeField] private PlayableDirector OnClickBlueFinCine1;
    [SerializeField] private PlayableDirector OnClickRoyalFinCine1;
    [SerializeField] private PlayableDirector OnClickVenessaFinCine1;
    [SerializeField] private PlayableDirector OnClickMikeFinCine1;

    void Start()
    {
        SubscribeToStoryEvents();
    }

    private void SubscribeToStoryEvents()
    {
        //CHARACTERS

        //professor
        InteractableProfessorFin.OnClickProfFinCine1 += PlayProfFinCine1;

        //limabear
        InteractableLimabearFin.OnClickLimaFinCine1 += PlayLimaFinCine1;

        //papa
        InteractablePapaFin.OnClickPapaFinCine1 += PlayPapaFinCine1;

        //blueberry
        InteractableBlueberryFin.OnClickBlueFinCine1 += PlayBlueFinCine1;

        //royal
        InteractableRoyalFin.OnClickRoyalFinCine1 += PlayRoyalFinCine1;

        //venessa
        InteractableVenessaFin.OnClickVenessaFinCine1 += PlayVenessaFinCine1;


        //OBJECTS

        //punther
        InteractablePuntherFin.OnClickPuntherFinCine1 += PlayPuntherFinCine1;
        //mike bath
        InteractableMikeBathFin.OnClickMikeFinCine1 += PlayMikeFinCine1;
    }
    

    //CHARACTERS

    // Professor
    private void PlayProfFinCine1()
    {
        OnClickProfFinCine1.Play();
        InteractableProfessorFin.OnClickProfFinCine1 -= PlayProfFinCine1;
    }

    // Limabear
    private void PlayLimaFinCine1()
    {
        OnClickLimaFinCine1.Play();
        InteractableLimabearFin.OnClickLimaFinCine1 -= PlayLimaFinCine1;
    }

    // Papa
    private void PlayPapaFinCine1()
    {
        OnClickPapaFinCine1.Play();
        InteractablePapaFin.OnClickPapaFinCine1 -= PlayPapaFinCine1;
    }

    // Blueberry
    private void PlayBlueFinCine1()
    {
        OnClickBlueFinCine1.Play();
        InteractableBlueberryFin.OnClickBlueFinCine1 -= PlayBlueFinCine1;
    }

    // Royal
    private void PlayRoyalFinCine1()
    {
        OnClickRoyalFinCine1.Play();
        InteractableRoyalFin.OnClickRoyalFinCine1 -= PlayRoyalFinCine1;
    }

    // Venessa
    private void PlayVenessaFinCine1()
    {
        OnClickVenessaFinCine1.Play();
        InteractableVenessaFin.OnClickVenessaFinCine1 -= PlayVenessaFinCine1;
    }

    //OBJECTS

    //Punther
    private void PlayPuntherFinCine1()
    {
        OnClickPuntherFinCine1.Play();
        InteractablePuntherFin.OnClickPuntherFinCine1 -= PlayPuntherFinCine1;
    }

    //Mike Bath
    private void PlayMikeFinCine1()
    {
        OnClickMikeFinCine1.Play();
        InteractableMikeBathFin.OnClickMikeFinCine1 -= PlayMikeFinCine1;
    }

}
