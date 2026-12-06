using System;
using UnityEngine;
using UnityEngine.Playables;

public class ActThreeCinematicDirector : MonoBehaviour
{
    [SerializeField] private PlayableDirector OnClickProfA3Cine1;
    [SerializeField] private PlayableDirector OnClickDetectA3Cine1;
    [SerializeField] private PlayableDirector OnClickPuntherA3Cine1;
    [SerializeField] private PlayableDirector OnClickLimaA3Cine1;
    [SerializeField] private PlayableDirector OnClickPapaA3Cine1;
    [SerializeField] private PlayableDirector OnClickBlueA3Cine1;
    [SerializeField] private PlayableDirector OnClickRoyalA3Cine1;
    [SerializeField] private PlayableDirector OnClickVenessaA3Cine1;
    [SerializeField] private PlayableDirector OnClickMikeA3Cine1;
    [SerializeField] private PlayableDirector OnClickCateringA3Cine1;
    [SerializeField] private PlayableDirector OnClickPhotoA3Cine1;
    [SerializeField] private PlayableDirector OnClickIsoA3Cine1;
    [SerializeField] private PlayableDirector OnClickCarA3Cine1;

    void Start()
    {
        SubscribeToStoryEvents();
    }

    private void SubscribeToStoryEvents()
    {
        //CHARACTERS

        //professor
        InteractableProfessorA3.OnClickProfA3Cine1 += PlayProfA3Cine1;

        //limabear
        InteractableLimabearA3.OnClickLimaA3Cine1 += PlayLimaA3Cine1;

        //papa
        InteractablePapaA3.OnClickPapaA3Cine1 += PlayPapaA3Cine1;

        //blueberry
        InteractableBlueberryA3.OnClickBlueA3Cine1 += PlayBlueA3Cine1;

        //royal
        InteractableRoyalA3.OnClickRoyalA3Cine1 += PlayRoyalA3Cine1;

        //venessa
        InteractableVenessaA3.OnClickVenessaA3Cine1 += PlayVenessaA3Cine1;


        //OBJECTS

        //detective
        InteractableDetectiveA3.OnClickDetectA3Cine1 += PlayDetectA3Cine1;
        //punther
        InteractablePuntherA3.OnClickPuntherA3Cine1 += PlayPuntherA3Cine1;
        //mike bath
        InteractableMikeBathA3.OnClickMikeA3Cine1 += PlayMikeA3Cine1;
        //catering table
        InteractableCateringA3.OnClickCateringA3Cine1 += PlayCateringA3Cine1;
        //punther photo
        InteractablePhotoA3.OnClickPhotoA3Cine1 += PlayPhotoA3Cine1;
        //big dice
        InteractableIsoA3.OnClickIsoA3Cine1 += PlayIsoA3Cine1;
        //old car
        InteractableCarA3.OnClickCarA3Cine1 += PlayCarA3Cine1;
    }
    

    //CHARACTERS

    // Professor
    private void PlayProfA3Cine1()
    {
        OnClickProfA3Cine1.Play();
        InteractableProfessorA3.OnClickProfA3Cine1 -= PlayProfA3Cine1;
    }

    // Limabear
    private void PlayLimaA3Cine1()
    {
        OnClickLimaA3Cine1.Play();
        InteractableLimabearA3.OnClickLimaA3Cine1 -= PlayLimaA3Cine1;
    }

    // Papa
    private void PlayPapaA3Cine1()
    {
        OnClickPapaA3Cine1.Play();
        InteractablePapaA3.OnClickPapaA3Cine1 -= PlayPapaA3Cine1;
    }

    // Blueberry
    private void PlayBlueA3Cine1()
    {
        OnClickBlueA3Cine1.Play();
        InteractableBlueberryA3.OnClickBlueA3Cine1 -= PlayBlueA3Cine1;
    }

    // Royal
    private void PlayRoyalA3Cine1()
    {
        OnClickRoyalA3Cine1.Play();
        InteractableRoyalA3.OnClickRoyalA3Cine1 -= PlayRoyalA3Cine1;
    }

    // Venessa
    private void PlayVenessaA3Cine1()
    {
        OnClickVenessaA3Cine1.Play();
        InteractableVenessaA3.OnClickVenessaA3Cine1 -= PlayVenessaA3Cine1;
    }

    //OBJECTS

    //Detective
    private void PlayDetectA3Cine1()
    {
        OnClickDetectA3Cine1.Play();
        InteractableDetectiveA3.OnClickDetectA3Cine1 -= PlayDetectA3Cine1;
    }

    //Punther
    private void PlayPuntherA3Cine1()
    {
        OnClickPuntherA3Cine1.Play();
        InteractablePuntherA3.OnClickPuntherA3Cine1 -= PlayPuntherA3Cine1;
    }

    //Mike Bath
    private void PlayMikeA3Cine1()
    {
        OnClickMikeA3Cine1.Play();
        InteractableMikeBathA3.OnClickMikeA3Cine1 -= PlayMikeA3Cine1;
    }

    //Catering Table
    private void PlayCateringA3Cine1()
    {
        OnClickCateringA3Cine1.Play();
        InteractableCateringA3.OnClickCateringA3Cine1 -= PlayCateringA3Cine1;
    }

    //Punther Photo
    private void PlayPhotoA3Cine1()
    {
        OnClickPhotoA3Cine1.Play();
        InteractablePhotoA3.OnClickPhotoA3Cine1 -= PlayPhotoA3Cine1;
    }

    //Big Dice
    private void PlayIsoA3Cine1()
    {
        OnClickIsoA3Cine1.Play();
        InteractableIsoA3.OnClickIsoA3Cine1 -= PlayIsoA3Cine1;
    }

    //Old Car
    private void PlayCarA3Cine1()
    {
        OnClickCarA3Cine1.Play();
        InteractableCarA3.OnClickCarA3Cine1 -= PlayCarA3Cine1;
    }

}
